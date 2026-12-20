using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UsbDevicesReport
{
	public string SchemaVersion { get; set; } = "1.0";


	public IReadOnlyList<UsbDeviceView> Devices { get; set; } = Array.Empty<UsbDeviceView>();


	public int TotalDevices { get; set; }

	public int HiddenOrdinary { get; set; }

	public int Infrastructure { get; set; }

	public string UsbIdsVersion { get; set; } = "";


	public int UnknownVidDevices { get; set; }
}
