namespace MRCheck.Contracts;

public sealed record StaffGroupResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public ScheduleGroup Group { get; set; } = new ScheduleGroup();

}
