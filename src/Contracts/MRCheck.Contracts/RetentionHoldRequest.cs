using System;

namespace MRCheck.Contracts;

public sealed record RetentionHoldRequest
{
	public string Reason { get; set; } = "";


	public DateTimeOffset? Until { get; set; }

	public bool Indefinite { get; set; }
}
