using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.BrowserHistory;

public sealed record BrowserHistoryResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public IReadOnlyList<BrowserFound> BrowsersFound { get; set; } = Array.Empty<BrowserFound>();


	public IReadOnlyList<BrowserHistoryEntry> Entries { get; set; } = Array.Empty<BrowserHistoryEntry>();


	public int EntriesScanned { get; set; }

	public int EntriesMatched { get; set; }

	public int EntriesShown { get; set; }

	public bool EntriesCapped { get; set; }

	public int ScanDirsVisited { get; set; }

	public bool ScanBudgetExhausted { get; set; }

	public bool FirefoxUnverified { get; set; }

	public string? Error { get; set; }
}
