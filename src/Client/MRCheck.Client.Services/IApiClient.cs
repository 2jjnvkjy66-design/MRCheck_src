using System.Threading;
using System.Threading.Tasks;
using MRCheck.Contracts;

namespace MRCheck.Client.Services;

public interface IApiClient
{
	string? ConnectionRoute => null;

	string ConnectionDiagnostics => "";

	Task<SessionResponse> ExchangeSessionAsync(string code, CancellationToken ct = default(CancellationToken));

	Task<ReportAcceptedResponse> SubmitReportAsync(ReportRequest report, CancellationToken ct = default(CancellationToken));
}
