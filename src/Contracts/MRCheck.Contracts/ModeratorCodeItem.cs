using System;

namespace MRCheck.Contracts;

public sealed record ModeratorCodeItem
{
	public string Code { get; set; } = "";


	public DateTimeOffset CreatedAt { get; set; }

	public bool Activated { get; set; }

	public string? Steamid64 { get; set; }

	public string? CheckId { get; set; }
}
