namespace MRCheck.Contracts;

public sealed record ReportSummaryResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public ReportSummary? Summary { get; set; }

	public int CurrentPromptVersion { get; set; }

	public bool Stale { get; set; }

	public string? StaleReason { get; set; }

	public string Status { get; set; } = "none";


	public string? Error { get; set; }

	public int Attempts { get; set; }

	public bool Frozen { get; set; }

	public bool GenerationEnabled { get; set; }
}
