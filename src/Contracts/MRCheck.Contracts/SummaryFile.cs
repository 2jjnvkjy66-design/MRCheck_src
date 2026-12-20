using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record SummaryFile
{
	public string Name { get; set; } = "";


	public string? Path { get; set; }

	public IReadOnlyList<string> Facts { get; set; } = Array.Empty<string>();

}
