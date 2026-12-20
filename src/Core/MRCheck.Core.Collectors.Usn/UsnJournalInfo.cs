using System;

namespace MRCheck.Core.Collectors.Usn;

public sealed record UsnJournalInfo
{
	public string? JournalId { get; set; }

	public long FirstUsn { get; set; }

	public long NextUsn { get; set; }

	public long MaxSizeBytes { get; set; }

	public DateTimeOffset? EarliestRecord { get; set; }

	public DateTimeOffset? LatestRecord { get; set; }

	public double? CoversHours { get; set; }

	public bool Truncated { get; set; }

	public string? TruncationReason { get; set; }

	public long RecordsScanned { get; set; }
}
