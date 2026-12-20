using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Discord;

public sealed record DiscordResult
{
	public string Status { get; set; } = "not_running";


	public string? Reason { get; set; }

	public int PipesFound { get; set; }

	public IReadOnlyList<DiscordAccount> Accounts { get; set; } = Array.Empty<DiscordAccount>();

}
