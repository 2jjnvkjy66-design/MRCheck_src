namespace MRCheck.Contracts;

public sealed record UsbSignalsPreviewResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public int ChecksSampled { get; set; }

	public int ChecksWithUsbData { get; set; }

	public int DevicesWithGroundsBefore { get; set; }

	public int DevicesWithGroundsAfter { get; set; }

	public int DevicesChanged { get; set; }
}
