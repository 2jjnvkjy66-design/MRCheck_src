namespace MRCheck.Core.Collectors.BrowserHistory;

public sealed record BrowserRawRow(string Url, string? Title, int VisitCount, long LastVisitRaw);
