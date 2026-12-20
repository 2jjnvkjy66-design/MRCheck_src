namespace MRCheck.Contracts;

public static class ScheduleKinds
{
	public const string Work = "work";

	public const string Off = "off";

	public const string Vacation = "vacation";

	public const string Sick = "sick";

	public const string None = "none";

	public const string Clear = "clear";

	public static bool IsOverrideKind(string? k)
	{
		switch (k)
		{
		case "work":
		case "off":
		case "vacation":
		case "sick":
			return true;
		default:
			return false;
		}
	}
}
