namespace MRCheck.Contracts;

public sealed record MsAccountCandidate
{
	public string? Email { get; set; }

	public bool HasCid { get; set; }

	public bool Mirrored { get; set; }
}
