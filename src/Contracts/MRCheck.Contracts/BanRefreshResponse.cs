namespace MRCheck.Contracts;

public sealed record BanRefreshResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public int Queued { get; set; }
}
