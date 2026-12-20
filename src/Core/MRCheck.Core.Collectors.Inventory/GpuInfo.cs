namespace MRCheck.Core.Collectors.Inventory;

public sealed record GpuInfo
{
	public string? Name { get; set; }

	public long? AdapterRamBytes { get; set; }

	public string? DriverVersion { get; set; }
}
