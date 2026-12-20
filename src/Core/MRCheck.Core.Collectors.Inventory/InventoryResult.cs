using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Inventory;

public sealed record InventoryResult
{
	public CpuInfo? Cpu { get; set; }

	public IReadOnlyList<MemoryModule> Memory { get; set; } = Array.Empty<MemoryModule>();


	public long? MemoryTotalBytes { get; set; }

	public BaseboardInfo? Baseboard { get; set; }

	public IReadOnlyList<DiskInfo> Disks { get; set; } = Array.Empty<DiskInfo>();


	public IReadOnlyList<GpuInfo> Gpus { get; set; } = Array.Empty<GpuInfo>();


	public IReadOnlyList<NetworkAdapterInfo> NetworkAdapters { get; set; } = Array.Empty<NetworkAdapterInfo>();


	public IReadOnlyList<PeripheralDevice> Peripherals { get; set; } = Array.Empty<PeripheralDevice>();


	public int WmiQueryFailures { get; set; }

	public string? Error { get; set; }
}
