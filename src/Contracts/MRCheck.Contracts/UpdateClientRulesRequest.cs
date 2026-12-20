namespace MRCheck.Contracts;

public sealed record UpdateClientRulesRequest
{
	public string MinVersion { get; set; } = "";


	public string? DownloadUrl { get; set; }
}
