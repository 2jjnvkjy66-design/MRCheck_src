using System;

namespace MRCheck.Contracts;

public sealed record DigestUsb
{
	public int DeviceCount { get; set; }

	public DateTimeOffset? LastConnect { get; set; }

	public string Section { get; set; } = "usb";

}
