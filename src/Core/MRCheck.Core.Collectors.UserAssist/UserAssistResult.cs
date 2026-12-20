using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.UserAssist;

public sealed record UserAssistResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public DateTimeOffset? HistoryEarliest { get; set; }

	public DateTimeOffset? HistoryLatest { get; set; }

	public int TotalEntries { get; set; }

	public int HiddenEntries { get; set; }

	public IReadOnlyList<UserAssistEntry> Entries { get; set; } = Array.Empty<UserAssistEntry>();


	public string? Error { get; set; }
}
