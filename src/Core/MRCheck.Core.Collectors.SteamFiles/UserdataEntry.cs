using System;

namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record UserdataEntry
{
	public string Accountid { get; set; } = "";


	public string? Steamid64 { get; set; }

	public DateTimeOffset? Created { get; set; }

	public DateTimeOffset? Modified { get; set; }

	public string? PersonaName { get; set; }

	public string? RustPlaytimeMinutes { get; set; }

	public string? RustLastPlayed { get; set; }

	public int InstalledAppCount { get; set; }

	public bool HasAccountStructure { get; set; }
}
