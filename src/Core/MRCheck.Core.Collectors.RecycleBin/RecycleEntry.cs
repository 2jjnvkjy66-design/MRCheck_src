using System;

namespace MRCheck.Core.Collectors.RecycleBin;

public sealed record RecycleEntry
{
	public string OriginalPath { get; set; } = "";


	public long Size { get; set; }

	public DateTimeOffset? DeletedAt { get; set; }
}
