using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Bam;

public sealed record BamResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public string? CurrentUserSid { get; set; }

	public bool DamPresent { get; set; }

	public DateTimeOffset? HistoryEarliest { get; set; }

	public DateTimeOffset? HistoryLatest { get; set; }

	public int TotalEntries { get; set; }

	public int HiddenEntries { get; set; }

	public IReadOnlyList<BamEntry> Entries { get; set; } = Array.Empty<BamEntry>();


	public string? Error { get; set; }
}
