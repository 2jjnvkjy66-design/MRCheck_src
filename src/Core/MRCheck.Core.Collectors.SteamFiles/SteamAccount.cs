using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record SteamAccount
{
	public List<string> Sources { get; set; } = new List<string>();


	public string? AccountName { get; set; }

	public string? PersonaName { get; set; }

	public bool? MostRecent { get; set; }

	public string? Timestamp { get; set; }

	public string? RustPlaytimeMinutes { get; set; }

	public List<string> GameStatsAppids { get; set; } = new List<string>();


	public DateTimeOffset? GameStatsChangedAt { get; set; }
}
