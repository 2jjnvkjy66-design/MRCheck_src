using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record ScheduleStaff
{
	public string Id { get; set; } = "";


	public string Name { get; set; } = "";


	public IReadOnlyList<string> GroupIds { get; set; } = Array.Empty<string>();


	public int SortOrder { get; set; }

	public bool IsActive { get; set; }

	public string? ModeratorId { get; set; }

	public string? ModeratorName { get; set; }

	public SchedulePattern? Pattern { get; set; }

	public IReadOnlyList<SchedulePattern> Patterns { get; set; } = Array.Empty<SchedulePattern>();


	public IReadOnlyList<ScheduleDay> Days { get; set; } = Array.Empty<ScheduleDay>();

}
