namespace MRCheck.Contracts;

public sealed record UpdateAccessRulesRequest
{
	public int AssignmentWindowMinutes { get; set; }

	public bool LegacyModeratorCodes { get; set; }
}
