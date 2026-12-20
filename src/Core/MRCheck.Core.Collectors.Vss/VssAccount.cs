using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Vss;

public sealed record VssAccount
{
	public IReadOnlyList<string> Sources { get; set; } = Array.Empty<string>();


	public string? AccountName { get; set; }

	public string? PersonaName { get; set; }
}
