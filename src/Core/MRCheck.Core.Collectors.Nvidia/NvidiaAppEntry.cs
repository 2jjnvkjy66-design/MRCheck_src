using System;

namespace MRCheck.Core.Collectors.Nvidia;

public sealed record NvidiaAppEntry
{
	public string Path { get; set; } = "";


	public DateTimeOffset? GraphicsAt { get; set; }

	public int Flag { get; set; }

	public bool Hidden { get; set; }

	public string? HiddenReason { get; set; }

	public bool IsSelf { get; set; }
}
