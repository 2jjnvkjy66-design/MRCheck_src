using System.Collections.Generic;
using MRCheck.Core.Collectors.BrowserHistory;

namespace MRCheck.Core.Native;

public sealed record BrowserDbReadResult(bool Ok, string? Error, IReadOnlyList<BrowserRawRow> Rows, double? FreelistPercent, bool Truncated);
