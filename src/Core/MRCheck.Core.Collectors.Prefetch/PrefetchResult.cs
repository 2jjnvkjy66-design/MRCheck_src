using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Prefetch;

public sealed record PrefetchResult
{
	public string? Path { get; set; }

	public bool Accessible { get; set; }

	public IReadOnlyList<PrefetchEntry> Entries { get; set; } = Array.Empty<PrefetchEntry>();


	public int Total { get; set; }

	public bool SteamSeen { get; set; }

	public bool RustSeen { get; set; }

	public string? Error { get; set; }
}
