namespace MRCheck.Core.Collectors.Rust;

public sealed record AppOwner
{
	public string Appid { get; set; } = "";


	public string? Name { get; set; }

	public string? LastOwnerSteamid64 { get; set; }
}
