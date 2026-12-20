namespace MRCheck.Contracts;

public sealed record ScheduleGroup
{
	public string Id { get; set; } = "";


	public string Name { get; set; } = "";


	public int SortOrder { get; set; }

	public int MemberCount { get; set; }
}
