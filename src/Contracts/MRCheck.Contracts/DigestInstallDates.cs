using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record DigestInstallDates
{
	public DateTimeOffset? RegistryInstall { get; set; }

	public DateTimeOffset? VolumeCreated { get; set; }

	public DateTimeOffset? ProfileCreated { get; set; }

	public bool Diverges { get; set; }

	public int? MaxSpreadDays { get; set; }

	public IReadOnlyList<DigestSourceOs> SourceOsBuilds { get; set; } = Array.Empty<DigestSourceOs>();


	public string Section { get; set; } = "context";

}
