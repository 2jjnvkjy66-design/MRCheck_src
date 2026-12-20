using System;

namespace MRCheck.Contracts;

public sealed record MagicRustBan
{
	public string Kind { get; set; } = "general";


	public string Reason { get; set; } = "";


	public string? Nickname { get; set; }

	public DateTimeOffset BanDate { get; set; }

	public int? Server { get; set; }

	public DateTimeOffset? UnbanTime { get; set; }

	public bool Active { get; set; }

	public bool UnbannedManually { get; set; }

	public DateTimeOffset UpdatedAt { get; set; }

	public bool AfterCheck { get; set; }
}
