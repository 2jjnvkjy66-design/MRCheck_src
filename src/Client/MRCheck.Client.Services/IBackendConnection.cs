using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace MRCheck.Client.Services;

public interface IBackendConnection
{
	string? RouteId { get; }

	string Diagnostics { get; }

	Task<HttpClient> GetClientAsync(CancellationToken ct);

	Task<HttpClient> ReselectAsync(CancellationToken ct);

	void Invalidate();
}
