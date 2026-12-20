using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record ReportDigest
{
	public IReadOnlyList<DigestBinary> BinariesOfInterest { get; set; } = Array.Empty<DigestBinary>();


	public int BinariesHidden { get; set; }

	public int BinariesNotChecked { get; set; }

	public IReadOnlyList<DigestPublisherGroup> BinaryGroups { get; set; } = Array.Empty<DigestPublisherGroup>();


	public int BinariesTruncated { get; set; }

	public int BinariesSignalTruncated { get; set; }

	public int BinariesTruncatedSigned { get; set; }

	public DigestInstallDates? InstallDates { get; set; }

	public DigestUsb? Usb { get; set; }

	public DigestBrowserHistory? BrowserHistory { get; set; }

	public IReadOnlyList<DigestCoverageGap> CoverageGaps { get; set; } = Array.Empty<DigestCoverageGap>();


	public int ApproxTokens { get; set; }
}
