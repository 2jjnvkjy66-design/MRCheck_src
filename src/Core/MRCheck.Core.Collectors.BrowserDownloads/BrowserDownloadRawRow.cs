namespace MRCheck.Core.Collectors.BrowserDownloads;

public sealed record BrowserDownloadRawRow(string? TargetPath, string? FinalUrl, string? TabUrl, long StartTime, long? ReceivedBytes, int State, string? Mime, bool PresentOnDisk);
