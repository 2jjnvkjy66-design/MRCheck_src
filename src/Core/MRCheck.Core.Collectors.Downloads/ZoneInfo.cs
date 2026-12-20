namespace MRCheck.Core.Collectors.Downloads;

public sealed record ZoneInfo
{
	public int? ZoneId { get; set; }

	public string? Host { get; set; }

	public string? Referrer { get; set; }
}
