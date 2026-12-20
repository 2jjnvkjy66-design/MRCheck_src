namespace MRCheck.Contracts;

public sealed record ScheduleDay
{
	public string Date { get; set; } = "";


	public bool Working { get; set; }

	public string Kind { get; set; } = "none";


	public string Source { get; set; } = "none";


	public string? ShiftStart { get; set; }

	public string? ShiftEnd { get; set; }

	public string? Note { get; set; }
}
