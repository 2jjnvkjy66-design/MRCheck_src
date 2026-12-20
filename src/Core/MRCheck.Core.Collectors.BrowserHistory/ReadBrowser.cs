using System.Collections.Generic;

namespace MRCheck.Core.Collectors.BrowserHistory;

public sealed record ReadBrowser(string Vendor, string Profile, string Kind, BrowserEngine Engine, IReadOnlyList<BrowserRawRow> Rows, double? FreelistPercent, bool Truncated);
