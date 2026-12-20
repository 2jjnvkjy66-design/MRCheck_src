using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.RecycleBin;

public sealed record RecycleBinResult
{
	public bool Accessible { get; set; }

	public bool OtherUsersRestricted { get; set; }

	public IReadOnlyList<RecycleEntry> Entries { get; set; } = Array.Empty<RecycleEntry>();


	public int Total { get; set; }

	public string? Error { get; set; }
}
