using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.BrowserDownloads;

public sealed record BrowserDownloadsResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public string? Error { get; set; }

	public int TotalSeen { get; set; }

	public int Shown { get; set; }

	public int DeletedFromDisk { get; set; }

	public bool Truncated { get; set; }

	public int SourceCount { get; set; }

	public IReadOnlyList<BrowserDownloadEntry> Entries { get; set; } = Array.Empty<BrowserDownloadEntry>();


	public int ScanDirsVisited { get; set; }

	public bool ScanBudgetExhausted { get; set; }
}
