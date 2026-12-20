namespace MRCheck.Contracts;

public sealed record ModeratorActivity
{
	public string Id { get; set; } = "";


	public string Name { get; set; } = "";


	public string? Steamid64 { get; set; }

	public string Role { get; set; } = "";


	public bool IsActive { get; set; }

	public int CodesCreated { get; set; }

	public int ChecksOpened { get; set; }
}
