using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Vss;

public sealed record VssResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public int SnapshotCount { get; set; }

	public int SnapshotsInspected { get; set; }

	public bool Truncated => SnapshotCount > SnapshotsInspected;

	public DateTimeOffset? Earliest { get; set; }

	public DateTimeOffset? Latest { get; set; }

	public IReadOnlyDictionary<string, VssAccount> Accounts { get; set; } = new Dictionary<string, VssAccount>();


	public IReadOnlyList<VssSnapshotSummary> Snapshots { get; set; } = Array.Empty<VssSnapshotSummary>();


	public IReadOnlyList<VssUserdataNoStructure> UserdataNoStructure { get; set; } = Array.Empty<VssUserdataNoStructure>();


	public string? Error { get; set; }
}
