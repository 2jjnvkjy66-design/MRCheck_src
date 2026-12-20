using System.Collections.Generic;
using MRCheck.Core.Collectors.BrowserHistory;

namespace MRCheck.Core.Collectors.BrowserDownloads;

public sealed record ReadDownloadsDb(string Browser, string Profile, BrowserEngine Engine, IReadOnlyList<BrowserDownloadRawRow> Rows);
