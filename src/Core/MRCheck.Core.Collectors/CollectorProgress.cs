namespace MRCheck.Core.Collectors;

public sealed record CollectorProgress
{
	public string TaskId { get; set; } = "";


	public int Index { get; set; }

	public int Total { get; set; }

	public CollectorStatus Status { get; set; }
}
