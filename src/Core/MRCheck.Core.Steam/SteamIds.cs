using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace MRCheck.Core.Steam;

public static class SteamIds
{
	public const long Base = 76561197960265728L;

	private static readonly Regex SteamId64 = new Regex("\\b7656119[0-9]{10}\\b", RegexOptions.Compiled);

	public static string? AccountIdToSteamId64(string? accountId)
	{
		if (!long.TryParse(accountId, out var result))
		{
			return null;
		}
		return (76561197960265728L + result).ToString();
	}

	public static string? SteamId64ToAccountId(string? steamId64)
	{
		if (!long.TryParse(steamId64, out var result))
		{
			return null;
		}
		return (result - 76561197960265728L).ToString();
	}

	public static IReadOnlyList<string> Extract(string? blob)
	{
		if (string.IsNullOrEmpty(blob))
		{
			return Array.Empty<string>();
		}
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.Ordinal);
		foreach (Match item in SteamId64.Matches(blob))
		{
			sortedSet.Add(item.Value);
		}
		return sortedSet.ToList();
	}

	public static IReadOnlyList<string> Extract(byte[]? blob)
	{
		if (blob == null || blob.Length == 0)
		{
			return Array.Empty<string>();
		}
		char[] array = new char[blob.Length];
		for (int i = 0; i < blob.Length; i++)
		{
			array[i] = (char)blob[i];
		}
		return Extract(new string(array));
	}
}
