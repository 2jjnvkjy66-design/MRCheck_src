using System;

namespace MRCheck.Contracts;

public sealed record PendingCode
{
	public string Steamid { get; set; } = "";


	public DateTimeOffset ExpiresAt { get; set; }

	public Moderator CreatedBy { get; set; } = new Moderator();


	public string? Code { get; set; }
}
