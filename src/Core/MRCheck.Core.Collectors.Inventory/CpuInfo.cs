namespace MRCheck.Core.Collectors.Inventory;

public sealed record CpuInfo
{
	public string? Name { get; set; }

	public int? Cores { get; set; }

	public int? LogicalProcessors { get; set; }
}
