using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Srum;

public sealed record SrumResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public string? CurrentUserSid { get; set; }

	public DateTimeOffset? HistoryEarliest { get; set; }

	public DateTimeOffset? HistoryLatest { get; set; }

	public int TotalApps { get; set; }

	public int HiddenApps { get; set; }

	public IReadOnlyList<SrumApp> Apps { get; set; } = Array.Empty<SrumApp>();


	public string? Error { get; set; }
}
