namespace MRCheck.Core.Collectors.Inventory;

public sealed record DiskInfo
{
	public string? Model { get; set; }

	public long? SizeBytes { get; set; }

	public string? MediaType { get; set; }

	public string? InterfaceType { get; set; }
}
