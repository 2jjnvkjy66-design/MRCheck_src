using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record DigestBrowserHistory
{
	public int DomainMatched { get; set; }

	public int KeywordMatched { get; set; }

	public int Scanned { get; set; }

	public int SourceCount { get; set; }

	public int TotalMatched { get; set; }

	public int Shown { get; set; }

	public bool Truncated { get; set; }

	public IReadOnlyList<DigestBrowserEntry> Entries { get; set; } = Array.Empty<DigestBrowserEntry>();


	public string Section { get; set; } = "browser_history";

}
