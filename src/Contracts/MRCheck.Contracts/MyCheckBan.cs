using System;

namespace MRCheck.Contracts;

public sealed record MyCheckBan
{
	public bool Banned { get; set; }

	public string? Reason { get; set; }

	public DateTimeOffset? BanDate { get; set; }
}
