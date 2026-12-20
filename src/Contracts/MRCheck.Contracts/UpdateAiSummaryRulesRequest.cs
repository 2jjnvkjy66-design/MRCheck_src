namespace MRCheck.Contracts;

public sealed record UpdateAiSummaryRulesRequest
{
	public string AttentionPrompt { get; set; } = "";

}
