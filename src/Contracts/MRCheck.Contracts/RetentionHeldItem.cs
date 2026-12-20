using System;

namespace MRCheck.Contracts;

public sealed record RetentionHeldItem
{
	public string CheckId { get; set; } = "";


	public string Steamid { get; set; } = "";


	public DateTimeOffset CreatedAt { get; set; }

	public DateTimeOffset HeldAt { get; set; }

	public DateTimeOffset? Until { get; set; }

	public bool Active { get; set; }

	public Moderator HeldBy { get; set; } = new Moderator();


	public string Reason { get; set; } = "";


	public bool RawPurged { get; set; }
}
