using System;

namespace MRCheck.Core.Collectors.BrowserHistory;

public sealed record BrowserFound
{
	public string Vendor { get; set; } = "";


	public string Profile { get; set; } = "";


	public string Kind { get; set; } = "";


	public string Engine { get; set; } = "";


	public int Scanned { get; set; }

	public int Matched { get; set; }

	public DateTimeOffset? Earliest { get; set; }

	public DateTimeOffset? Latest { get; set; }

	public double? FreelistPercent { get; set; }

	public bool Truncated { get; set; }

	public bool Unverified { get; set; }
}
