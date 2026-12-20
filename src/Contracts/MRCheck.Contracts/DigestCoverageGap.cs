namespace MRCheck.Contracts;

public sealed record DigestCoverageGap
{
	public string Source { get; set; } = "";


	public string Status { get; set; } = "";


	public string Reason { get; set; } = "";


	public string Section { get; set; } = "coverage";

}
