using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record ExternalDiscordResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public string Steamid { get; set; } = "";


	public int ChecksTotal { get; set; }

	public DateTimeOffset? LastCheckAt { get; set; }

	public IReadOnlyList<ExternalDiscordAccount> DiscordAccounts { get; set; } = Array.Empty<ExternalDiscordAccount>();

}
