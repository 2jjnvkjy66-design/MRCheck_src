namespace MRCheck.Contracts;

public sealed record CreateStaffGroupRequest
{
	public string Name { get; set; } = "";


	public int? SortOrder { get; set; }
}
