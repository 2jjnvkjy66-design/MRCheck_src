using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record AssignmentsResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public IReadOnlyList<AssignmentItem> Items { get; set; } = Array.Empty<AssignmentItem>();


	public bool LegacyCodesEnabled { get; set; }

	public int WindowMinutes { get; set; }
}
