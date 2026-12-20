using System;

namespace MRCheck.Contracts;

public sealed record PlayerMeResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public string Steamid { get; set; } = "";


	public string? PersonaName { get; set; }

	public string State { get; set; } = "no_assignment";


	public DateTimeOffset? Deadline { get; set; }

	public string ConsentVersion { get; set; } = "consent-2026-12b";


	public DateTimeOffset? ConsentAcceptedAt { get; set; }

	public PlayerCode? Code { get; set; }

	public int CodesIssued { get; set; }

	public int CodesMax { get; set; }
}
