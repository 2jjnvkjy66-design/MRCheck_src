namespace MRCheck.Core.Collectors.Discord;

public sealed record DiscordAccount
{
	public string Id { get; set; } = "";


	public string? Username { get; set; }

	public string? GlobalName { get; set; }

	public int Pipe { get; set; }
}
