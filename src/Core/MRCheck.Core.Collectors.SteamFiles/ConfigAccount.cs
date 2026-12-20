namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record ConfigAccount
{
	public string AccountName { get; set; } = "";


	public string? Steamid64 { get; set; }
}
