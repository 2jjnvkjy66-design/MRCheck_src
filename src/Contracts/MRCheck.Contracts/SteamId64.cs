using System;
using System.Text.RegularExpressions;

namespace MRCheck.Contracts;

public static class SteamId64
{
	public const ulong IndividualBase = 76561197960265728uL;

	public const ulong IndividualMax = 76561199999999999uL;

	private static readonly Regex CandidateRx = new Regex("(?<!\\d)7656119\\d{10}(?!\\d)", RegexOptions.Compiled);

	public static bool IsValid(string? value)
	{
		if (string.IsNullOrEmpty(value) || value.Length != 17)
		{
			return false;
		}
		foreach (char c in value)
		{
			if ((c < '0' || c > '9') ? true : false)
			{
				return false;
			}
		}
		if (!value.StartsWith("7656119", StringComparison.Ordinal))
		{
			return false;
		}
		if (ulong.TryParse(value, out var result))
		{
			if (result >= 76561197960265728L)
			{
				return result <= 76561199999999999L;
			}
			return false;
		}
		return false;
	}

	public static string? Extract(string? input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return null;
		}
		foreach (Match item in CandidateRx.Matches(input))
		{
			if (IsValid(item.Value))
			{
				return item.Value;
			}
		}
		return null;
	}

	public static bool LooksLikeVanityUrl(string? input)
	{
		if (!string.IsNullOrEmpty(input))
		{
			return input.Contains("steamcommunity.com/id/", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
