namespace MRCheck.Core.Signing;

public sealed record SignatureInfo
{
	public string State { get; set; } = "";


	public string? Reason { get; set; }

	public string? Publisher { get; set; }
}
