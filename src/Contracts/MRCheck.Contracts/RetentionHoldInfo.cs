using System;

namespace MRCheck.Contracts;

public sealed record RetentionHoldInfo
{
	public bool Active { get; set; }

	public DateTimeOffset HeldAt { get; set; }

	public DateTimeOffset? Until { get; set; }

	public Moderator HeldBy { get; set; } = new Moderator();


	public string Reason { get; set; } = "";

}
