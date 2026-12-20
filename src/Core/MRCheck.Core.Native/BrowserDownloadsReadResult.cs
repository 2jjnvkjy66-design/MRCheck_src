using System.Collections.Generic;
using MRCheck.Core.Collectors.BrowserDownloads;

namespace MRCheck.Core.Native;

public sealed record BrowserDownloadsReadResult(bool Ok, string? Error, IReadOnlyList<BrowserDownloadRawRow> Rows);
