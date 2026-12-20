using System;

namespace MRCheck.Contracts;

public sealed record ReportSummary
{
	public string Id { get; set; } = "";


	public string Text { get; set; } = "";


	public SummaryContent? Content { get; set; }

	public int PromptVersion { get; set; }

	public string Provider { get; set; } = "";


	public string Model { get; set; } = "";


	public DateTimeOffset GeneratedAt { get; set; }

	public string InputHash { get; set; } = "";


	public int? PromptTokens { get; set; }

	public int? CompletionTokens { get; set; }

	public int? TotalTokens { get; set; }
}
