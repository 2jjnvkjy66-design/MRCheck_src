using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace MRCheck.Client.Services;

public sealed class FixedBackendConnection : IBackendConnection
{
	[CompilerGenerated]
	private HttpClient _003Chttp_003EP;

	public string? RouteId => "fixed";

	public string Diagnostics => "";

	public FixedBackendConnection(HttpClient http)
	{
		_003Chttp_003EP = http;
	}

	public Task<HttpClient> GetClientAsync(CancellationToken ct)
	{
		return Task.FromResult(_003Chttp_003EP);
	}

	public Task<HttpClient> ReselectAsync(CancellationToken ct)
	{
		return Task.FromResult(_003Chttp_003EP);
	}

	public void Invalidate()
	{
	}
}
