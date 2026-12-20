using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UsbDeviceFacts
{
	public string Vid { get; set; } = "";


	public string Pid { get; set; } = "";


	public string? ClassGuid { get; set; }

	public string? Service { get; set; }

	public string? ContainerId { get; set; }

	public bool HasOwnSerial { get; set; }

	public IReadOnlyList<string> CompatibleIds { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> HardwareIds { get; set; } = Array.Empty<string>();


	public string? DeviceDesc { get; set; }

	public string? FriendlyName { get; set; }

	public string? Mfg { get; set; }

	public DateTimeOffset? FirstConnect { get; set; }

	public DateTimeOffset? LastConnect { get; set; }

	public DateTimeOffset? LastRemoval { get; set; }
}
