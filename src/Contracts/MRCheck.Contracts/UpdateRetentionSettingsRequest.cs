namespace MRCheck.Contracts;

public sealed record UpdateRetentionSettingsRequest
{
	public int Days { get; set; }
}
