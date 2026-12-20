using System;

namespace MRCheck.Core.Collectors.Usb;

public sealed record UsbDevice
{
	public string? Vendor { get; set; }

	public string? Product { get; set; }

	public string? Revision { get; set; }

	public string? FriendlyName { get; set; }

	public DateTimeOffset? FirstConnect { get; set; }

	public DateTimeOffset? LastConnect { get; set; }

	public DateTimeOffset? LastRemoval { get; set; }

	public string? DatesReason { get; set; }
}
