namespace MRCheck.Contracts;

public sealed record ClientRules
{
	public string MinVersion { get; set; } = "";


	public string? DownloadUrl { get; set; }
}
