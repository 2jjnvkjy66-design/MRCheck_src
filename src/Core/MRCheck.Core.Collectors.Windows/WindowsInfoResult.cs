using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Windows;

public sealed record WindowsInfoResult
{
	public DateTimeOffset? WindowsInstallDate { get; set; }

	public int? WindowsAgeDays { get; set; }

	public string? ProductName { get; set; }

	public string? Build { get; set; }

	public string? UserProfile { get; set; }

	public DateTimeOffset? UserProfileCreated { get; set; }

	public DateTimeOffset? VolumeCCreated { get; set; }

	public IReadOnlyList<SourceOsEntry> SourceOsBuilds { get; set; } = Array.Empty<SourceOsEntry>();


	public int? PrefetchEnabledValue { get; set; }

	public string? Error { get; set; }
}
