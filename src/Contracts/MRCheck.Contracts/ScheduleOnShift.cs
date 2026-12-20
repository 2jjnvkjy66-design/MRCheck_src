using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record ScheduleOnShift
{
	public string StaffId { get; set; } = "";


	public string Name { get; set; } = "";


	public IReadOnlyList<string> GroupIds { get; set; } = Array.Empty<string>();


	public string ShiftStart { get; set; } = "";


	public string ShiftEnd { get; set; } = "";


	public DateTimeOffset Since { get; set; }

	public DateTimeOffset Until { get; set; }
}
