namespace MRCheck.Contracts;

public sealed record AiSummaryRules
{
	public string AttentionPrompt { get; set; } = "";


	public int PromptVersion { get; set; }

	public string? FramePrompt { get; set; }
}
