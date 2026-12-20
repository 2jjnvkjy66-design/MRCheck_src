using System;

namespace MRCheck.Core.Collectors.Rust;

public sealed record RustAppmanifest
{
	public string? Path { get; set; }

	public string? LastOwner { get; set; }

	public string? LastOwnerSteamid64 { get; set; }

	public string? LastUpdated { get; set; }

	public string? InstallDir { get; set; }

	public string? SizeOnDisk { get; set; }

	public DateTimeOffset? FileCreated { get; set; }

	public DateTimeOffset? FileModified { get; set; }
}
