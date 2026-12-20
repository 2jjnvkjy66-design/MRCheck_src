using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record ScheduleResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public string From { get; set; } = "";


	public string To { get; set; } = "";


	public string Today { get; set; } = "";


	public bool CanEdit { get; set; }

	public IReadOnlyList<ScheduleGroup> Groups { get; set; } = Array.Empty<ScheduleGroup>();


	public IReadOnlyList<ScheduleStaff> Staff { get; set; } = Array.Empty<ScheduleStaff>();


	public IReadOnlyList<ScheduleOnShift> OnShift { get; set; } = Array.Empty<ScheduleOnShift>();

}
