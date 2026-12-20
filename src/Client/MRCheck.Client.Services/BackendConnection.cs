using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;

namespace MRCheck.Client.Services;

public sealed class BackendConnection : IBackendConnection
{
	public const string PingPath = "/api/ping";

	private readonly IReadOnlyList<BackendRoute> _routes;

	private readonly Func<BackendRoute, HttpMessageHandler> _handlerFactory;

	private readonly TimeSpan _probeTimeout;

	private readonly TimeSpan _requestTimeout;

	private readonly Dictionary<string, HttpClient> _clients = new Dictionary<string, HttpClient>();

	private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

	private HttpClient? _selected;

	public string? RouteId { get; private set; }

	public string Diagnostics { get; private set; } = "";


	public BackendConnection(IReadOnlyList<BackendRoute> routes, Func<BackendRoute, HttpMessageHandler>? handlerFactory = null, TimeSpan? probeTimeout = null, TimeSpan? requestTimeout = null)
	{
		if (routes.Count == 0)
		{
			throw new ArgumentException("Нет путей до сервера.", "routes");
		}
		_routes = routes;
		_handlerFactory = handlerFactory ?? new Func<BackendRoute, HttpMessageHandler>(DefaultHandler);
		_probeTimeout = probeTimeout ?? TimeSpan.FromSeconds(5.0);
		_requestTimeout = requestTimeout ?? TimeSpan.FromSeconds(30.0);
	}

	public static IReadOnlyList<BackendRoute> BuildRoutes(Uri primary, int fallbackPort, bool systemProxyApplies)
	{
		string text = primary.Port.ToString(CultureInfo.InvariantCulture);
		List<BackendRoute> list = new List<BackendRoute>
		{
			new BackendRoute(text, primary, UseProxy: true)
		};
		if (systemProxyApplies)
		{
			list.Add(new BackendRoute(text + "d", primary, UseProxy: false));
		}
		if (primary.Scheme == Uri.UriSchemeHttps && primary.Port == 443 && fallbackPort > 0 && fallbackPort != 443)
		{
			list.Add(new BackendRoute(fallbackPort.ToString(CultureInfo.InvariantCulture), new UriBuilder(primary)
			{
				Port = fallbackPort
			}.Uri, UseProxy: false));
		}
		return list;
	}

	public static bool SystemProxyApplies(Uri uri)
	{
		try
		{
			IWebProxy defaultProxy = HttpClient.DefaultProxy;
			if (defaultProxy.IsBypassed(uri))
			{
				return false;
			}
			Uri proxy = defaultProxy.GetProxy(uri);
			return (object)proxy != null && proxy != uri;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public async Task<HttpClient> GetClientAsync(CancellationToken ct)
	{
		HttpClient selected = _selected;
		if (selected != null)
		{
			return selected;
		}
		return await SelectAsync(ct);
	}

	public Task<HttpClient> ReselectAsync(CancellationToken ct)
	{
		_selected = null;
		return SelectAsync(ct);
	}

	public void Invalidate()
	{
		_selected = null;
	}

	private async Task<HttpClient> SelectAsync(CancellationToken ct)
	{
		await _lock.WaitAsync(ct);
		try
		{
			HttpClient selected = _selected;
			if (selected != null)
			{
				return selected;
			}
			List<string> diag = new List<string>();
			foreach (BackendRoute route in _routes)
			{
				HttpClient client = ClientFor(route);
				string text = await ProbeAsync(client, ct);
				diag.Add(route.Id + ":" + text);
				if (!(text != "ok"))
				{
					Diagnostics = string.Join(' ', diag);
					RouteId = route.Id;
					_selected = client;
					return client;
				}
			}
			Diagnostics = string.Join(' ', diag);
			RouteId = null;
			throw new BackendUnreachableException(Diagnostics);
		}
		finally
		{
			_lock.Release();
		}
	}

	private HttpClient ClientFor(BackendRoute route)
	{
		if (_clients.TryGetValue(route.Id, out HttpClient value))
		{
			return value;
		}
		value = new HttpClient(_handlerFactory(route))
		{
			BaseAddress = route.BaseAddress,
			Timeout = _requestTimeout
		};
		_clients[route.Id] = value;
		return value;
	}

	private async Task<string> ProbeAsync(HttpClient client, CancellationToken ct)
	{
		using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
		cts.CancelAfter(_probeTimeout);
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/ping");
			using (await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token))
			{
				return "ok";
			}
		}
		catch (OperationCanceledException) when (!ct.IsCancellationRequested)
		{
			return "timeout";
		}
		catch (Exception ex2) when (!(ex2 is OperationCanceledException))
		{
			return Classify(ex2);
		}
	}

	public static string Classify(Exception ex)
	{
		if (ex is HttpRequestException { HttpRequestError: var httpRequestError } ex2)
		{
			switch (httpRequestError)
			{
			case HttpRequestError.NameResolutionError:
				return "dns";
			case HttpRequestError.SecureConnectionError:
				return "tls";
			case HttpRequestError.ProxyTunnelError:
				return "proxy";
			case HttpRequestError.ConnectionError:
			{
				SocketException ex4 = FindSocket(ex2);
				if (ex4 != null)
				{
					return ex4.SocketErrorCode switch
					{
						SocketError.ConnectionRefused => "refused", 
						SocketError.ConnectionReset => "reset", 
						SocketError.TimedOut => "timeout", 
						_ => "conn", 
					};
				}
				return "conn";
			}
			default:
			{
				if (ex2.InnerException is AuthenticationException)
				{
					return "tls";
				}
				SocketException ex3 = FindSocket(ex2);
				if (ex3 != null && ex3.SocketErrorCode == SocketError.ConnectionReset)
				{
					return "reset";
				}
				return "net";
			}
			}
		}
		if (ex is AuthenticationException)
		{
			return "tls";
		}
		return "err";
	}

	private static SocketException? FindSocket(Exception ex)
	{
		for (Exception innerException = ex.InnerException; innerException != null; innerException = innerException.InnerException)
		{
			if (innerException is SocketException result)
			{
				return result;
			}
		}
		return null;
	}

	private HttpMessageHandler DefaultHandler(BackendRoute route)
	{
		return new SocketsHttpHandler
		{
			UseProxy = route.UseProxy,
			ConnectTimeout = _probeTimeout,
			AutomaticDecompression = DecompressionMethods.None
		};
	}
}
