using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using MRCheck.Contracts;

namespace MRCheck.Client.Services;

public sealed class ApiClient : IApiClient
{
	internal static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
	};

	private readonly IBackendConnection _connection;

	public const string ClientVersionHeader = "X-MRCheck-Client-Version";

	public const string ConsentVersionHeader = "X-MRCheck-Consent-Version";

	public string? ConnectionRoute => _connection.RouteId;

	public string ConnectionDiagnostics => _connection.Diagnostics;

	public ApiClient(IBackendConnection connection)
	{
		_connection = connection;
	}

	public ApiClient(HttpClient http)
		: this(new FixedBackendConnection(http))
	{
	}

	public async Task<SessionResponse> ExchangeSessionAsync(string code, CancellationToken ct = default(CancellationToken))
	{
		HttpClient httpClient = await _connection.GetClientAsync(ct);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/session/" + Uri.EscapeDataString(code));
		request.Headers.TryAddWithoutValidation("X-MRCheck-Client-Version", SystemInfo.ClientVersion);
		request.Headers.TryAddWithoutValidation("X-MRCheck-Consent-Version", "consent-2026-12b");
		try
		{
			using HttpResponseMessage response = await httpClient.SendAsync(request, ct);
			return await ReadAsync<SessionResponse>(response, ct);
		}
		catch (Exception ex) when (IsNetwork(ex, ct))
		{
			_connection.Invalidate();
			throw;
		}
	}

	public async Task<ReportAcceptedResponse> SubmitReportAsync(ReportRequest report, CancellationToken ct = default(CancellationToken))
	{
		HttpClient client = await _connection.GetClientAsync(ct);
		ReportAcceptedResponse result = default(ReportAcceptedResponse);
		int num;
		try
		{
			using HttpResponseMessage response2 = await client.PostAsJsonAsync("/api/report", report, Json, ct);
			result = await ReadAsync<ReportAcceptedResponse>(response2, ct);
			return result;
		}
		catch (Exception ex) when (IsNetwork(ex, ct))
		{
			num = 1;
		}
		if (num == 1)
		{
			using (HttpResponseMessage response2 = await (await _connection.ReselectAsync(ct)).PostAsJsonAsync("/api/report", report, Json, ct))
			{
				return await ReadAsync<ReportAcceptedResponse>(response2, ct);
			}
		}
		return result;
	}

	private static bool IsNetwork(Exception ex, CancellationToken ct)
	{
		if (!(ex is HttpRequestException))
		{
			if (ex is TaskCanceledException)
			{
				return !ct.IsCancellationRequested;
			}
			return false;
		}
		return true;
	}

	private static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken ct)
	{
		string json = await response.Content.ReadAsStringAsync(ct);
		if (!response.IsSuccessStatusCode)
		{
			ErrorResponse errorResponse = null;
			try
			{
				errorResponse = JsonSerializer.Deserialize<ErrorResponse>(json, Json);
			}
			catch (Exception)
			{
			}
			throw new ApiException((int)response.StatusCode, errorResponse?.Error.Code ?? "http_error", errorResponse?.Error.Message ?? $"HTTP {response.StatusCode}");
		}
		T val = JsonSerializer.Deserialize<T>(json, Json);
		if (val == null)
		{
			throw new ApiException((int)response.StatusCode, "invalid_response", "Пустой ответ сервера.");
		}
		return val;
	}
}
