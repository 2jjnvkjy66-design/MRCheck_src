using System;

namespace MRCheck.Core.Collectors.BrowserDownloads;

public sealed record BrowserDownloadEntry
{
	public string FileName { get; set; } = "";


	public string? Extension { get; set; }

	public string? Host { get; set; }

	public string? Url { get; set; }

	public string? TabHost { get; set; }

	public DateTimeOffset? DownloadedAt { get; set; }

	public long? Bytes { get; set; }

	public string State { get; set; } = "";


	public bool PresentOnDisk { get; set; }

	public string? Mime { get; set; }

	public string Browser { get; set; } = "";


	public string Profile { get; set; } = "";

}
