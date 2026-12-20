using System;

namespace MRCheck.Core.Collectors.Prefetch;

public sealed record PrefetchEntry
{
	public string Exe { get; set; } = "";


	public DateTimeOffset? LastRun { get; set; }

	public DateTimeOffset? Created { get; set; }
}
