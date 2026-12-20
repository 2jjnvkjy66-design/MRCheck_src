using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Eac;

public sealed record EacResult
{
	public IReadOnlyList<EacPath> Paths { get; set; } = Array.Empty<EacPath>();


	public string? Error { get; set; }
}
