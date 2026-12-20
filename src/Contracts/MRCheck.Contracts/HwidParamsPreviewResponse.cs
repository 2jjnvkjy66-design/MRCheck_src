namespace MRCheck.Contracts;

public sealed record HwidParamsPreviewResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public int ChecksSampled { get; set; }

	public int SameMachineBefore { get; set; }

	public int SameMachineAfter { get; set; }

	public int ProbablyRelatedBefore { get; set; }

	public int ProbablyRelatedAfter { get; set; }

	public int BandChanged { get; set; }
}
