using System;

namespace MRCheck.Contracts;

public sealed record ExternalDiscordAccount
{
	public string DiscordId { get; set; } = "";


	public string? Username { get; set; }

	public string? GlobalName { get; set; }

	public DateTimeOffset FirstSeenAt { get; set; }

	public DateTimeOffset LastSeenAt { get; set; }

	public int ChecksCount { get; set; }
}
