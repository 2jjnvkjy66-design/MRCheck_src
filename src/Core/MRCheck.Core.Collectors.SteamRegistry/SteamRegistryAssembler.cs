using System;
using System.Collections.Generic;
using System.Linq;
using MRCheck.Core.Steam;

namespace MRCheck.Core.Collectors.SteamRegistry;

public static class SteamRegistryAssembler
{
	private static readonly string[] ValueWhitelist = new string[5] { "AutoLoginUser", "LastGameNameUsed", "PseudoUUID", "SteamPath", "SourceModInstallPath" };

	public static SteamRegistryResult Assemble(IReadOnlyDictionary<string, object?> steamValues, object? activeUser, IReadOnlyList<string> userSubKeys)
	{
		Dictionary<string, List<string>> accounts = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
		string[] valueWhitelist = ValueWhitelist;
		foreach (string key in valueWhitelist)
		{
			if (steamValues.TryGetValue(key, out object value) && value != null)
			{
				dictionary[key] = ((value is byte[] inArray) ? Convert.ToHexString(inArray).ToLowerInvariant() : value);
			}
		}
		string text = null;
		if (TryAccountId(activeUser, out var id) && id != 0L)
		{
			text = SteamIds.AccountIdToSteamId64(id.ToString());
			if (text != null)
			{
				AddSource(text, "registry:ActiveProcess");
			}
		}
		foreach (string userSubKey in userSubKeys)
		{
			if (userSubKey.Length != 0 && !(userSubKey == "0") && userSubKey.All(char.IsDigit))
			{
				string text2 = SteamIds.AccountIdToSteamId64(userSubKey);
				if (text2 != null)
				{
					AddSource(text2, "registry:Users");
				}
			}
		}
		return new SteamRegistryResult
		{
			Accounts = accounts,
			Values = dictionary,
			ActiveUserSteamid64 = text
		};
		void AddSource(string sid, string source)
		{
			if (!accounts.TryGetValue(sid, out List<string> value2))
			{
				value2 = new List<string>();
				accounts[sid] = value2;
			}
			value2.Add(source);
		}
	}

	private static bool TryAccountId(object? value, out long id)
	{
		if (!(value is int num))
		{
			if (!(value is long num2))
			{
				if (!(value is uint num3))
				{
					if (value is string s && long.TryParse(s, out var result))
					{
						id = result;
						return true;
					}
					id = 0L;
					return false;
				}
				uint num4 = num3;
				id = num4;
				return true;
			}
			long num5 = num2;
			id = num5;
			return true;
		}
		int num6 = num;
		id = num6;
		return true;
	}
}
