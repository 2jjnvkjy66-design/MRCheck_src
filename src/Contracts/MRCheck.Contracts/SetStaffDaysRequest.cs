namespace MRCheck.Contracts;

public sealed record SetStaffDaysRequest
{
	public string From { get; set; } = "";


	public string To { get; set; } = "";


	public string Kind { get; set; } = "";


	public string? ShiftStart { get; set; }

	public string? ShiftEnd { get; set; }

	public string? Note { get; set; }
}
