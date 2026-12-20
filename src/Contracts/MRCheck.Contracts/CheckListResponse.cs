using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record CheckListResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public IReadOnlyList<CheckSummary> Items { get; set; } = Array.Empty<CheckSummary>();


	public string? NextCursor { get; set; }

	public int? Total { get; set; }
}
