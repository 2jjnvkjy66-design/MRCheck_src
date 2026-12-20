using System;

namespace MRCheck.Core.Native;

public record struct UsnJournalMeta
{
	public ulong JournalId { get; set; }

	public long FirstUsn { get; set; }

	public long NextUsn { get; set; }

	public long LowestValidUsn { get; set; }

	public long MaxUsn { get; set; }

	public ulong MaxSizeBytes { get; set; }

	public ulong AllocationDelta { get; set; }

	public DateTimeOffset? EarliestRecord { get; set; }

	public DateTimeOffset? LatestRecord { get; set; }
}
