using System;

namespace MRCheck.Contracts;

public sealed record AssignmentItem
{
	public string Id { get; set; } = "";


	public string Steamid { get; set; } = "";


	public string? PersonaName { get; set; }

	public DateTimeOffset CreatedAt { get; set; }

	public DateTimeOffset LoginUntil { get; set; }

	public Moderator CreatedBy { get; set; } = new Moderator();


	public string Stage { get; set; } = "assigned";


	public DateTimeOffset? PlayerLoggedInAt { get; set; }

	public DateTimeOffset? ConsentAt { get; set; }

	public DateTimeOffset? CodeIssuedAt { get; set; }

	public int CodesIssued { get; set; }

	public DateTimeOffset? ClientStartedAt { get; set; }

	public DateTimeOffset? ReportReceivedAt { get; set; }

	public string? CheckId { get; set; }

	public bool Manual { get; set; }
}
