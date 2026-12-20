using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record SessionResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public string SessionToken { get; set; } = "";


	public string Steamid { get; set; } = "";


	public DateTimeOffset ExpiresAt { get; set; }

	public IReadOnlyList<CollectionTask> Tasks { get; set; } = Array.Empty<CollectionTask>();


	public ClientUpdate? ClientUpdate { get; set; }

	public string? PersonaName { get; set; }

	public bool ConsentOnSite { get; set; }

	public DateTimeOffset? ConsentAcceptedAt { get; set; }

	public string? ConsentTextVersion { get; set; }
}
