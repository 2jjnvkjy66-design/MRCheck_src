namespace MRCheck.Core.Collectors.Inventory;

public sealed record RawUsbNode
{
	public string? Vid { get; set; }

	public string? Pid { get; set; }

	public string? Serial { get; set; }

	public string? FriendlyName { get; set; }

	public string? DeviceDesc { get; set; }

	public string? Mfg { get; set; }
}
