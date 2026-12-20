namespace MRCheck.Core.Collectors.Vss;

public sealed record VssArtifactHit
{
	public string Artifact { get; set; } = "";


	public string Steamid64 { get; set; } = "";


	public string? AccountName { get; set; }

	public string? PersonaName { get; set; }
}
