namespace MRCheck.Contracts;

public sealed record GrantAccessRequest
{
	public string Steamid64 { get; set; } = "";


	public string Name { get; set; } = "";


	public string Role { get; set; } = "";

}
