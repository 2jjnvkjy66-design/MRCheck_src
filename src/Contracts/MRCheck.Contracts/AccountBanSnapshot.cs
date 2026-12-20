using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record AccountBanSnapshot
{
	public string Steamid { get; set; } = "";


	public DateTimeOffset? CheckedAt { get; set; }

	public bool SteamAvailable { get; set; }

	public string? SteamReason { get; set; }

	public bool VacBanned { get; set; }

	public int VacBanCount { get; set; }

	public bool VacInWindow { get; set; }

	public int? DaysSinceLastBan { get; set; }

	public int GameBanCount { get; set; }

	public bool GameBanRelevant { get; set; }

	public string? GameBanGateNote { get; set; }

	public bool? OwnsRust { get; set; }

	public string? ProfileVisibility { get; set; }

	public IReadOnlyList<MagicRustBan> MagicRustBans { get; set; } = Array.Empty<MagicRustBan>();


	public DateTimeOffset? BanlistUpdatedAt { get; set; }
}
