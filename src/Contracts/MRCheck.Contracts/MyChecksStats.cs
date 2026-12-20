namespace MRCheck.Contracts;

public sealed record MyChecksStats
{
	public int ChecksInPeriod { get; set; }

	public int CodesIssued { get; set; }

	public int CodesWithoutReport { get; set; }
}
