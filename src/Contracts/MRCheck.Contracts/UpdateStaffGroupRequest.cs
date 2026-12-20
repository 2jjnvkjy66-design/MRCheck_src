namespace MRCheck.Contracts;

public sealed record UpdateStaffGroupRequest
{
	public string? Name { get; set; }

	public int? SortOrder { get; set; }
}
