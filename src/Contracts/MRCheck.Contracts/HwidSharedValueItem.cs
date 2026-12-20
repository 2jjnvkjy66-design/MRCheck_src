using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record HwidSharedValueItem
{
	public string Kind { get; set; } = "";


	public IReadOnlyList<string> Labels { get; set; } = Array.Empty<string>();


	public int Checks { get; set; }

	public int Players { get; set; }

	public int Machines { get; set; }

	public string Reason { get; set; } = "";

}
