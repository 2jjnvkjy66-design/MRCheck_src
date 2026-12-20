using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record AccountGameStats
{
	public IReadOnlyList<string> Games { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> OtherAppids { get; set; } = Array.Empty<string>();


	public DateTimeOffset? FileChangedAt { get; set; }
}
