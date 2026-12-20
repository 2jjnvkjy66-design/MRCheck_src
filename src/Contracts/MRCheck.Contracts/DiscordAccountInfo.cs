namespace MRCheck.Contracts;

public sealed record DiscordAccountInfo
{
	public string DiscordId { get; set; } = "";


	public string? Username { get; set; }

	public string? GlobalName { get; set; }
}
