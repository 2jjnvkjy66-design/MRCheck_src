namespace MRCheck.Core.Collectors.Usb;

public sealed record UsbDeviceRaw
{
	public string ClassKey { get; set; } = "";


	public string InstanceId { get; set; } = "";


	public string? FriendlyName { get; set; }

	public byte[]? FirstInstall { get; set; }

	public byte[]? LastArrival { get; set; }

	public byte[]? LastRemoval { get; set; }

	public UsbDateAccess Access { get; set; }
}
