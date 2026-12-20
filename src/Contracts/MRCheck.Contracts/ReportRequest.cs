using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record ReportRequest
{
	public string? SchemaVersion { get; set; }

	public string? SessionToken { get; set; }

	public ReportMeta? Meta { get; set; }

	public Dictionary<string, object>? Collected { get; set; }

	public IReadOnlyList<TaskError>? TaskErrors { get; set; }
}
