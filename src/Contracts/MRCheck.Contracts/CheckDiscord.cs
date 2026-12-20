using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record CheckDiscord
{
	public string? Status { get; set; }

	public string? Reason { get; set; }

	public IReadOnlyList<DiscordAccountInfo> Accounts { get; set; } = Array.Empty<DiscordAccountInfo>();

}
