using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Amcache;

public sealed record AmcacheResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public DateTimeOffset? HistoryEarliest { get; set; }

	public DateTimeOffset? HistoryLatest { get; set; }

	public int Total { get; set; }

	public int HiddenCount { get; set; }

	public int AbsentCount { get; set; }

	public int VolumeUnavailableCount { get; set; }

	public IReadOnlyList<AmcacheFile> Files { get; set; } = Array.Empty<AmcacheFile>();


	public int DriversTotal { get; set; }

	public int DriversUnsigned { get; set; }

	public IReadOnlyList<AmcacheDriver> UnsignedDrivers { get; set; } = Array.Empty<AmcacheDriver>();


	public int SignaturesChecked { get; set; }

	public bool SignaturesTruncated { get; set; }

	public string? Error { get; set; }
}
