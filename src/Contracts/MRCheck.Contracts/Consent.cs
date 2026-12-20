using System;

namespace MRCheck.Contracts;

public sealed record Consent
{
	public DateTimeOffset? AcceptedAt { get; set; }

	public string? TextVersion { get; set; }
}
