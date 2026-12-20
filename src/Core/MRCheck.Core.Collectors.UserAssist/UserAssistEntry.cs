using System;

namespace MRCheck.Core.Collectors.UserAssist;

public sealed record UserAssistEntry
{
	public string Path { get; set; } = "";


	public bool PathResolved { get; set; }

	public string FileName { get; set; } = "";


	public int RunCount { get; set; }

	public DateTimeOffset? LastRun { get; set; }

	public bool IsShortcut { get; set; }

	public bool Hidden { get; set; }

	public string? HiddenReason { get; set; }

	public bool IsSelf { get; set; }
}
