using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using MRCheck.Core.Steam;

namespace MRCheck.Core.Collectors.SteamFiles;

public static class SteamLiveIds
{
	public enum Location
	{
		ControllerConfigs,
		UserGameStats,
		Coplay
	}

	public sealed record LocationSpec(string Name, string RelativeDir, Location Kind);

	public sealed record Hit(string Steamid64, Location Kind, string? Appid, DateTimeOffset? Mtime);

	public sealed record Aggregate(List<string> Sources, List<string> GameStatsAppids, DateTimeOffset? GameStatsChangedAt);

	public static readonly IReadOnlyList<LocationSpec> DefaultSpecs = new LocationSpec[3]
	{
		new LocationSpec("controller_configs", "steamapps\\common\\Steam Controller Configs", Location.ControllerConfigs),
		new LocationSpec("user_game_stats", "appcache\\stats", Location.UserGameStats),
		new LocationSpec("coplay", "config", Location.Coplay)
	};

	private static readonly Regex UserGameStatsRx = new Regex("^UserGameStats_(\\d+)_(\\d+)\\.bin$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex CoplayRx = new Regex("^coplay_(7656119\\d{10}|7656120\\d{10})\\.vdf$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex AccountIdRx = new Regex("^\\d{1,10}$", RegexOptions.Compiled);

	public static IReadOnlyList<LocationSpec> SelectSpecs(IReadOnlyList<string>? names)
	{
		if (names == null || names.Count == 0)
		{
			return DefaultSpecs;
		}
		Dictionary<string, LocationSpec> byName = DefaultSpecs.ToDictionary<LocationSpec, string>((LocationSpec s) => s.Name, StringComparer.OrdinalIgnoreCase);
		List<LocationSpec> list = (from n in names
			select byName.GetValueOrDefault(n) into s
			where (object)s != null
			select (s)).ToList();
		if (list.Count <= 0)
		{
			return DefaultSpecs;
		}
		return list;
	}

	public static (string Steamid64, string? Appid)? ParseName(Location kind, string name)
	{
		switch (kind)
		{
		case Location.ControllerConfigs:
			if (AccountIdRx.IsMatch(name) && name != "0")
			{
				string text2 = SteamIds.AccountIdToSteamId64(name);
				if (text2 != null)
				{
					return (text2, null);
				}
			}
			return null;
		case Location.UserGameStats:
		{
			Match match2 = UserGameStatsRx.Match(name);
			if (match2.Success && match2.Groups[1].Value != "0")
			{
				string text = SteamIds.AccountIdToSteamId64(match2.Groups[1].Value);
				if (text != null)
				{
					return (text, match2.Groups[2].Value);
				}
			}
			return null;
		}
		case Location.Coplay:
		{
			Match match = CoplayRx.Match(name);
			if (!match.Success)
			{
				return null;
			}
			return (match.Groups[1].Value, null);
		}
		default:
			return null;
		}
	}

	public static Dictionary<string, Aggregate> BuildAggregates(IEnumerable<Hit> hits)
	{
		Dictionary<string, Dictionary<Location, List<Hit>>> dictionary = new Dictionary<string, Dictionary<Location, List<Hit>>>(StringComparer.Ordinal);
		foreach (Hit hit in hits)
		{
			if (!string.IsNullOrEmpty(hit.Steamid64) && !(hit.Steamid64 == "0"))
			{
				if (!dictionary.TryGetValue(hit.Steamid64, out var value))
				{
					value = (dictionary[hit.Steamid64] = new Dictionary<Location, List<Hit>>());
				}
				if (!value.TryGetValue(hit.Kind, out var value2))
				{
					value2 = (value[hit.Kind] = new List<Hit>());
				}
				value2.Add(hit);
			}
		}
		Dictionary<string, Aggregate> dictionary3 = new Dictionary<string, Aggregate>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, Dictionary<Location, List<Hit>>> item in dictionary)
		{
			item.Deconstruct(out var key, out var value3);
			string key2 = key;
			Dictionary<Location, List<Hit>> dictionary4 = value3;
			List<string> list2 = new List<string>();
			if (dictionary4.TryGetValue(Location.ControllerConfigs, out var value4))
			{
				list2.Add("Steam Controller Configs (папка аккаунта" + When(value4) + ")");
			}
			if (dictionary4.TryGetValue(Location.Coplay, out var value5))
			{
				list2.Add("config\\coplay_<id>.vdf (имя файла" + When(value5) + ")");
			}
			List<string> gameStatsAppids = new List<string>();
			DateTimeOffset? gameStatsChangedAt = null;
			if (dictionary4.TryGetValue(Location.UserGameStats, out var value6))
			{
				gameStatsAppids = (from h in value6
					select h.Appid into a
					where !string.IsNullOrEmpty(a)
					select (a)).Distinct().OrderBy<string, string>((string a) => a, StringComparer.Ordinal).ToList();
				DateTimeOffset dateTimeOffset = (from h in value6
					where h.Mtime.HasValue
					select h.Mtime.Value).DefaultIfEmpty().Max();
				gameStatsChangedAt = ((dateTimeOffset == default(DateTimeOffset)) ? null : new DateTimeOffset?(dateTimeOffset));
			}
			dictionary3[key2] = new Aggregate(list2, gameStatsAppids, gameStatsChangedAt);
		}
		return dictionary3;
	}

	private static string When(List<Hit> hits)
	{
		DateTimeOffset dateTimeOffset = (from h in hits
			where h.Mtime.HasValue
			select h.Mtime.Value).DefaultIfEmpty().Max();
		if (!(dateTimeOffset == default(DateTimeOffset)))
		{
			return ", файл изменён " + dateTimeOffset.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		}
		return "";
	}
}
