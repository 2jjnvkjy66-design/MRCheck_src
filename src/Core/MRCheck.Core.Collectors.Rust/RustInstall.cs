using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Rust;

public sealed record RustInstall
{
	public string? Path { get; set; }

	public DateTimeOffset? Created { get; set; }

	public DateTimeOffset? Modified { get; set; }

	public IReadOnlyList<RustCfgFile> CfgFiles { get; set; } = Array.Empty<RustCfgFile>();


	public bool CfgDirExists { get; set; }
}
