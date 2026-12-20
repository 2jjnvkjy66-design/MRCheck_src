using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Nvidia;

public sealed record NvidiaAppTimestampsResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public int Total { get; set; }

	public int HiddenCount { get; set; }

	public int MalformedCount { get; set; }

	public IReadOnlyList<NvidiaAppEntry> Entries { get; set; } = Array.Empty<NvidiaAppEntry>();


	public string? Error { get; set; }
}
