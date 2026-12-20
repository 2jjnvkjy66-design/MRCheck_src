using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record FoundAccount
{
	public string Steamid { get; set; } = "";


	public IReadOnlyList<string> Sources { get; set; } = Array.Empty<string>();


	public string? AccountName { get; set; }

	public string? PersonaName { get; set; }

	public DateTimeOffset? NameFromCheckAt { get; set; }

	public AccountGameStats? GameStats { get; set; }

	public DateTimeOffset? UsnDeletedAt { get; set; }

	public DateTimeOffset? LastSteamLoginAt { get; set; }

	public DateTimeOffset? LastRustLaunchAt { get; set; }

	public DateTimeOffset? LastActivityAt { get; set; }

	public string? LastActivitySource { get; set; }
}
