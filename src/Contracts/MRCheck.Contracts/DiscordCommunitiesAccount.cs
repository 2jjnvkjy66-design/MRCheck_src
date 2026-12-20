using System.Text.Json;

namespace MRCheck.Contracts;

public sealed record DiscordCommunitiesAccount
{
	public string DiscordId { get; set; } = "";


	public string? Error { get; set; }

	public JsonElement? Communities { get; set; }
}
