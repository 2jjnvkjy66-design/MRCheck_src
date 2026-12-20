using System;

namespace MRCheck.Contracts;

public sealed record CheckSummary
{
	public string Id { get; set; } = "";


	public string Steamid { get; set; } = "";


	public DateTimeOffset CreatedAt { get; set; }

	public bool IsAdmin { get; set; }

	public bool CoverageComplete { get; set; }

	public Moderator Moderator { get; set; } = new Moderator();


	public DateTimeOffset? RawPurgedAt { get; set; }

	public bool RetentionHeld { get; set; }
}
