using System;
using System.Collections.Generic;
using MRCheck.Contracts;

namespace MRCheck.Core.Collectors.Usb;

public sealed record UsbHistoryResult
{
	public bool Accessible { get; set; }

	public string? Reason { get; set; }

	public DateTimeOffset? SystemBootTime { get; set; }

	public IReadOnlyList<UsbDevice> Devices { get; set; } = Array.Empty<UsbDevice>();


	public IReadOnlyList<UsbDeviceFacts> UsbDevices { get; set; } = Array.Empty<UsbDeviceFacts>();


	public string? Error { get; set; }
}
