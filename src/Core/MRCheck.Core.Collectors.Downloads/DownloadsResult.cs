using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Downloads;

public sealed record DownloadsResult
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public string? DownloadsPath { get; set; }

	public DateTimeOffset? FolderLastModified { get; set; }

	public int Total { get; set; }

	public int HiddenCount { get; set; }

	public IReadOnlyDictionary<string, int> HiddenCategories { get; set; } = new Dictionary<string, int>();


	public int WithMotw { get; set; }

	public IReadOnlyList<string> ShownExtensions { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> ScanDirs { get; set; } = Array.Empty<string>();


	public bool Truncated { get; set; }

	public IReadOnlyList<DownloadFile> Files { get; set; } = Array.Empty<DownloadFile>();


	public IReadOnlyList<ExternalZonedFile> ExternalZoned { get; set; } = Array.Empty<ExternalZonedFile>();


	public string? Error { get; set; }
}
