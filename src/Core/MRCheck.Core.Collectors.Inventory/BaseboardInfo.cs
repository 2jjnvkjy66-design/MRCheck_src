namespace MRCheck.Core.Collectors.Inventory;

public sealed record BaseboardInfo
{
	public string? Manufacturer { get; set; }

	public string? Product { get; set; }
}
