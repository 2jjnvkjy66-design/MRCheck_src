using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Pca;

public sealed record PcaResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public int Total { get; set; }

	public int HiddenCount { get; set; }

	public int AbsentCount { get; set; }

	public int VolumeUnavailableCount { get; set; }

	public IReadOnlyList<PcaEntry> Entries { get; set; } = Array.Empty<PcaEntry>();


	public string? Error { get; set; }
}
