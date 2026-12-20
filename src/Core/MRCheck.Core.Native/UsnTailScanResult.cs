namespace MRCheck.Core.Native;

public sealed record UsnTailScanResult
{
	public bool Truncated { get; set; }

	public string? TruncationReason { get; set; }

	public long CoveredFromUsn { get; set; }

	public long RecordsScanned { get; set; }
}
