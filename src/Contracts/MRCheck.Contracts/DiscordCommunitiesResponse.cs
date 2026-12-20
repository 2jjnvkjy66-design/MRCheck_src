using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record DiscordCommunitiesResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public bool Enabled { get; set; }

	public IReadOnlyList<DiscordCommunitiesAccount> Accounts { get; set; } = Array.Empty<DiscordCommunitiesAccount>();

}
