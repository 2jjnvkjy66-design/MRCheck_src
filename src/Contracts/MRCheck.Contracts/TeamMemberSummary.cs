namespace MRCheck.Contracts;

public sealed record TeamMemberSummary
{
	public Moderator Moderator { get; set; } = new Moderator();


	public int ChecksInPeriod { get; set; }

	public int CodesIssued { get; set; }

	public int CodesWithoutReport { get; set; }
}
