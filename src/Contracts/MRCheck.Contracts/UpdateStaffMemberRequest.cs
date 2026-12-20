using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UpdateStaffMemberRequest
{
	public string? Name { get; set; }

	public IReadOnlyList<string>? GroupIds { get; set; }

	public string? ModeratorId { get; set; }

	public int? SortOrder { get; set; }

	public bool? IsActive { get; set; }
}
