namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record LoginUsersAccount
{
	public string Steamid64 { get; set; } = "";


	public string? AccountName { get; set; }

	public string? PersonaName { get; set; }

	public bool MostRecent { get; set; }

	public string? Timestamp { get; set; }
}
