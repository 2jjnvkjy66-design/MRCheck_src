namespace MRCheck.Contracts;

public static class ConsentPolicy
{
	public const string IdentityDisclosureVersion = "consent-2026-11a";

	public const string DiscordDisclosureVersion = "consent-2026-12a";

	public const string EmailDisclosureVersion = "consent-2026-12b";

	public static bool AllowsIdentityCollection(string? clientConsentVersion)
	{
		if (string.IsNullOrWhiteSpace(clientConsentVersion))
		{
			return false;
		}
		return string.CompareOrdinal(clientConsentVersion.Trim(), "consent-2026-11a") >= 0;
	}

	public static bool AllowsDiscordCollection(string? consentVersion)
	{
		if (string.IsNullOrWhiteSpace(consentVersion))
		{
			return false;
		}
		return string.CompareOrdinal(consentVersion.Trim(), "consent-2026-12a") >= 0;
	}

	public static bool AllowsEmailCollection(string? consentVersion)
	{
		if (string.IsNullOrWhiteSpace(consentVersion))
		{
			return false;
		}
		return string.CompareOrdinal(consentVersion.Trim(), "consent-2026-12b") >= 0;
	}
}
