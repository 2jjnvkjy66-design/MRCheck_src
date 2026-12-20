using System;

namespace MRCheck.Contracts;

public sealed record DigestSourceOs
{
	public string? ProductName { get; set; }

	public string? Build { get; set; }

	public string? DisplayVersion { get; set; }

	public DateTimeOffset? InstallDate { get; set; }
}
