namespace MRCheck.Contracts;

public sealed record GrantByModerator
{
	public Moderator? Moderator { get; set; }

	public string? Steamid64 { get; set; }

	public int Count { get; set; }
}
