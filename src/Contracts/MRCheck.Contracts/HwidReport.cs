using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record HwidReport
{
	public IReadOnlyList<HwidComponent> Components { get; set; } = Array.Empty<HwidComponent>();


	public string? MachineGuidAlt { get; set; }

	public int WmiQueryFailures { get; set; }

	public IReadOnlyList<MsAccountCandidate> MsAccounts { get; set; } = Array.Empty<MsAccountCandidate>();


	public string? Error { get; set; }
}
