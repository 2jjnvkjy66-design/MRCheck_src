using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record HwidSharedValuesResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public int MinMachines { get; set; }

	public IReadOnlyList<HwidSharedValueItem> Items { get; set; } = Array.Empty<HwidSharedValueItem>();

}
