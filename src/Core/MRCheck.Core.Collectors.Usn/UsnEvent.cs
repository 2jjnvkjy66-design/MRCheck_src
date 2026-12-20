using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Usn;

public sealed record UsnEvent
{
	public string FileName { get; set; } = "";


	public IReadOnlyList<string> Reasons { get; set; } = Array.Empty<string>();


	public DateTimeOffset? Timestamp { get; set; }

	public double? HoursAgo { get; set; }
}
