using System;

namespace MRCheck.Core.Collectors.Rust;

public sealed record RustCfgFile
{
	public string Name { get; set; } = "";


	public DateTimeOffset? Modified { get; set; }

	public DateTimeOffset? Created { get; set; }
}
