namespace MRCheck.Contracts;

public sealed record MailIdentityHash
{
	public string LocalMask { get; set; } = "";


	public string Domain { get; set; } = "";


	public string? Sha256 { get; set; }
}
