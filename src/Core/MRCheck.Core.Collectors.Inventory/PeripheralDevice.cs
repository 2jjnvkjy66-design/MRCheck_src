namespace MRCheck.Core.Collectors.Inventory;

public sealed record PeripheralDevice
{
	public string Name { get; set; } = "";


	public string? Manufacturer { get; set; }
}
