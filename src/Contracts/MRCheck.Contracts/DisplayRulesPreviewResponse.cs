namespace MRCheck.Contracts;

public sealed record DisplayRulesPreviewResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public int ChecksSampled { get; set; }

	public int VisibleBefore { get; set; }

	public int VisibleAfter { get; set; }

	public int HiddenBefore { get; set; }

	public int HiddenAfter { get; set; }
}
