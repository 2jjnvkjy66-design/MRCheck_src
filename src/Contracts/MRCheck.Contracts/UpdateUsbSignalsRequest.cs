using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UpdateUsbSignalsRequest
{
	public IReadOnlyList<string> MicrocontrollerVids { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> NonHidVendorVids { get; set; } = Array.Empty<string>();


	public int MaxDevices { get; set; }
}
