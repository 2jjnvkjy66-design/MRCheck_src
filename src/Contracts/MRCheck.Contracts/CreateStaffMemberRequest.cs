using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record CreateStaffMemberRequest
{
	public string Name { get; set; } = "";


	public IReadOnlyList<string> GroupIds { get; set; } = Array.Empty<string>();


	public string? ModeratorId { get; set; }

	public int? SortOrder { get; set; }

	public SetStaffPatternRequest? Pattern { get; set; }
}
