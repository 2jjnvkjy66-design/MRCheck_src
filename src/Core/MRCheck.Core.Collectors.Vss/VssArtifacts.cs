using System;
using System.Collections.Generic;
using System.Linq;
using MRCheck.Core.Steam;

namespace MRCheck.Core.Collectors.Vss;

public static class VssArtifacts
{
	public const string ConfigVdf = "config.vdf";

	public const string LoginUsers = "loginusers.vdf";

	public const string Userdata = "userdata";

	public static readonly IReadOnlyList<VssArtifactSpec> DefaultSpecs = new VssArtifactSpec[3]
	{
		new VssArtifactSpec("config.vdf", "config\\config.vdf", VssArtifactMode.ConfigVdf),
		new VssArtifactSpec("loginusers.vdf", "config\\loginusers.vdf", VssArtifactMode.LoginUsers),
		new VssArtifactSpec("userdata", "userdata", VssArtifactMode.UserdataDir)
	};

	public static IReadOnlyList<VssArtifactSpec> SelectSpecs(IReadOnlyList<string>? names)
	{
		if (names == null || names.Count == 0)
		{
			return DefaultSpecs;
		}
		Dictionary<string, VssArtifactSpec> byLabel = DefaultSpecs.ToDictionary<VssArtifactSpec, string>((VssArtifactSpec s) => s.Label, StringComparer.OrdinalIgnoreCase);
		VssArtifactSpec value;
		List<VssArtifactSpec> list = (from n in names
			select (!byLabel.TryGetValue(n, out value)) ? null : value into s
			where (object)s != null
			select (s)).ToList();
		if (list.Count <= 0)
		{
			return DefaultSpecs;
		}
		return list;
	}

	public static IEnumerable<VssArtifactHit> FromConfigVdf(string? text)
	{
		List<VssArtifactHit> hits = new List<VssArtifactHit>();
		if (string.IsNullOrEmpty(text))
		{
			return hits;
		}
		Walk(VdfParser.Parse(text));
		return hits;
		void Walk(Dictionary<string, object?> node)
		{
			foreach (KeyValuePair<string, object> item in node)
			{
				item.Deconstruct(out var key, out var value);
				string text2 = key;
				object obj = value;
				if (text2 == "Accounts" && obj is Dictionary<string, object> dictionary)
				{
					foreach (KeyValuePair<string, object> item2 in dictionary)
					{
						item2.Deconstruct(out key, out value);
						string accountName = key;
						if (value is Dictionary<string, object> dictionary2 && dictionary2.GetValueOrDefault("SteamID") is string text3 && !string.IsNullOrEmpty(text3))
						{
							hits.Add(new VssArtifactHit
							{
								Artifact = "config.vdf",
								Steamid64 = text3,
								AccountName = accountName
							});
						}
					}
				}
				if (obj is Dictionary<string, object> node2)
				{
					Walk(node2);
				}
			}
		}
	}

	public static IEnumerable<VssArtifactHit> FromLoginUsers(string? text)
	{
		List<VssArtifactHit> list = new List<VssArtifactHit>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		if (!(VdfParser.Dig(VdfParser.Parse(text), "users") is Dictionary<string, object> dictionary))
		{
			return list;
		}
		foreach (var (text3, obj2) in dictionary)
		{
			if (!string.IsNullOrEmpty(text3))
			{
				Dictionary<string, object> dictionary2 = obj2 as Dictionary<string, object>;
				list.Add(new VssArtifactHit
				{
					Artifact = "loginusers.vdf",
					Steamid64 = text3,
					AccountName = (dictionary2?.GetValueOrDefault("AccountName") as string),
					PersonaName = (dictionary2?.GetValueOrDefault("PersonaName") as string)
				});
			}
		}
		return list;
	}

	public static IEnumerable<VssArtifactHit> FromUserdataDirs(IEnumerable<string>? dirNames)
	{
		List<VssArtifactHit> list = new List<VssArtifactHit>();
		if (dirNames == null)
		{
			return list;
		}
		foreach (string dirName in dirNames)
		{
			if (!string.IsNullOrEmpty(dirName) && !(dirName == "0") && dirName.All(char.IsDigit))
			{
				string text = SteamIds.AccountIdToSteamId64(dirName);
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(new VssArtifactHit
					{
						Artifact = "userdata",
						Steamid64 = text
					});
				}
			}
		}
		return list;
	}

	public static IReadOnlyList<VssUserdataNoStructure> WeakUserdataDirs(IEnumerable<string>? dirNames)
	{
		List<VssUserdataNoStructure> list = new List<VssUserdataNoStructure>();
		if (dirNames == null)
		{
			return list;
		}
		foreach (string dirName in dirNames)
		{
			if (!string.IsNullOrEmpty(dirName) && !(dirName == "0") && dirName.All(char.IsDigit))
			{
				string text = SteamIds.AccountIdToSteamId64(dirName);
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(new VssUserdataNoStructure
					{
						Accountid = dirName,
						Steamid64 = text
					});
				}
			}
		}
		return list;
	}
}
