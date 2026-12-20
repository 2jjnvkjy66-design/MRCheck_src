namespace MRCheck.Core.Collectors.Inventory;

public sealed record MemoryModule
{
	public long? CapacityBytes { get; set; }

	public int? SpeedMhz { get; set; }

	public string? Manufacturer { get; set; }

	public string? PartNumber { get; set; }
}
