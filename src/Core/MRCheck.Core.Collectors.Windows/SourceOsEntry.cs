using System;

namespace MRCheck.Core.Collectors.Windows;

public sealed record SourceOsEntry
{
	public string KeyName { get; set; } = "";


	public string? ProductName { get; set; }

	public string? Build { get; set; }

	public string? DisplayVersion { get; set; }

	public DateTimeOffset? InstallDate { get; set; }
}
