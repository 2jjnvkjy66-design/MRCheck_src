namespace MRCheck.Contracts;

public sealed record PlayerConsentRequest
{
	public string TextVersion { get; set; } = "";


	public bool Accepted { get; set; }
}
