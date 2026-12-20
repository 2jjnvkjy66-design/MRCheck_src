using System;

namespace MRCheck.Core.Collectors.BrowserHistory;

public sealed record BrowserHistoryEntry
{
	public string Domain { get; set; } = "";


	public string Title { get; set; } = "";


	public string? Url { get; set; }

	public DateTimeOffset? LastVisit { get; set; }

	public DateTimeOffset? FirstVisit { get; set; }

	public int VisitCount { get; set; }

	public int DistinctUrls { get; set; }

	public string Source { get; set; } = "";


	public string MatchedByRule { get; set; } = "";


	public string MatchedByTerm { get; set; } = "";

}
