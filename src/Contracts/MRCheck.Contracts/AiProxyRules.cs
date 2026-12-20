namespace MRCheck.Contracts;

public sealed record AiProxyRules
{
	public string Host { get; set; } = "";


	public int Port { get; set; }

	public string Username { get; set; } = "";


	public bool PasswordSet { get; set; }

	public bool UsesEnvFallback { get; set; }
}
