using System;

namespace MRCheck.Contracts;

public sealed record DigestBrowserEntry
{
	public string Domain { get; set; } = "";


	public string? Title { get; set; }

	public DateTimeOffset? LastVisit { get; set; }

	public int VisitCount { get; set; }

	public int DistinctUrls { get; set; }

	public string MatchedByRule { get; set; } = "";


	public string MatchedByTerm { get; set; } = "";


	public string Source { get; set; } = "";

}
