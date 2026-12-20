using System;

namespace MRCheck.Contracts;

public static class ClientVersioning
{
	public static bool TryParse(string? raw, out Version version)
	{
		version = new Version(0, 0);
		string text = raw?.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			return Version.TryParse(text, out version);
		}
		return false;
	}

	public static bool IsOutdated(string? current, string? minimum)
	{
		if (TryParse(minimum, out Version version) && TryParse(current, out Version version2))
		{
			return version2 < version;
		}
		return false;
	}
}
