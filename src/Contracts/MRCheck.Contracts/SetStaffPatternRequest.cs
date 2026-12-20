namespace MRCheck.Contracts;

public sealed record SetStaffPatternRequest
{
	public string? EffectiveFrom { get; set; }

	public string AnchorDate { get; set; } = "";


	public int WorkDays { get; set; }

	public int OffDays { get; set; }

	public string ShiftStart { get; set; } = "";


	public string ShiftEnd { get; set; } = "";

}
