namespace MRCheck.Contracts;

public sealed record AiProxyCheckItem
{
	public string Provider { get; set; } = "";


	public bool Reachable { get; set; }

	public int? StatusCode { get; set; }

	public long LatencyMs { get; set; }

	public string? Error { get; set; }
}
