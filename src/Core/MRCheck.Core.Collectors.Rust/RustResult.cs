using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Rust;

public sealed record RustResult
{
	public IReadOnlyList<string> LibraryPaths { get; set; } = Array.Empty<string>();


	public RustAppmanifest? Appmanifest { get; set; }

	public RustInstall? Install { get; set; }

	public IReadOnlyList<AppOwner> AppOwners { get; set; } = Array.Empty<AppOwner>();


	public IReadOnlyList<RustPlayerLog> PlayerLog { get; set; } = Array.Empty<RustPlayerLog>();


	public string? LocallowPath { get; set; }

	public bool LocallowExists { get; set; }

	public int PlayerprefsValueCount { get; set; }

	public string? Error { get; set; }
}
