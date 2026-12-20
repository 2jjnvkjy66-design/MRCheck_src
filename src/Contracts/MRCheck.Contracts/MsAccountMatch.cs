using System;

namespace MRCheck.Contracts;

public sealed record MsAccountMatch
{
	public string CheckId { get; set; } = "";


	public string Steamid { get; set; } = "";


	public DateTimeOffset CreatedAt { get; set; }

	public Moderator Moderator { get; set; } = new Moderator();


	public bool AlsoMachineMatch { get; set; }
}
