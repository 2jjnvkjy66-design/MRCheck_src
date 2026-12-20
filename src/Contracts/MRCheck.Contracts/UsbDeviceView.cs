using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UsbDeviceView
{
	public string Vid { get; set; } = "";


	public string Pid { get; set; } = "";


	public string? VendorName { get; set; }

	public string? ProductName { get; set; }

	public string Name { get; set; } = "";


	public IReadOnlyList<string> ClassCodes { get; set; } = Array.Empty<string>();


	public bool KnownVid { get; set; }

	public bool HasOwnSerial { get; set; }

	public DateTimeOffset? FirstConnect { get; set; }

	public DateTimeOffset? LastConnect { get; set; }

	public DateTimeOffset? LastRemoval { get; set; }

	public IReadOnlyList<UsbGround> Grounds { get; set; } = Array.Empty<UsbGround>();

}
