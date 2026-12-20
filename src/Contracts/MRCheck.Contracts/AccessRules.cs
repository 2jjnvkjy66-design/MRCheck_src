namespace MRCheck.Contracts;

public sealed record AccessRules
{
	public int AssignmentWindowMinutes { get; set; }

	public bool LegacyModeratorCodes { get; set; }
}
