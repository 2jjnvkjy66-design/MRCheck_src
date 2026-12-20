using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Rust;

public sealed record RustPlayerLog
{
	public string Name { get; set; } = "";


	public DateTimeOffset? Created { get; set; }

	public DateTimeOffset? Modified { get; set; }

	public IReadOnlyList<string> Servers { get; set; } = Array.Empty<string>();

}
