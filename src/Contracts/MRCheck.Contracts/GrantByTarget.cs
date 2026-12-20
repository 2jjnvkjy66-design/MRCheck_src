namespace MRCheck.Contracts;

public sealed record GrantByTarget
{
	public string Steamid64 { get; set; } = "";


	public int Count { get; set; }
}
