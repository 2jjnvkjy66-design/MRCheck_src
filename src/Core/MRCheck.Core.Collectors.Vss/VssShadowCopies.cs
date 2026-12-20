using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MRCheck.Core.Collectors.Vss;

public static class VssShadowCopies
{
	private const string NoSnapshots = "Теневых копий тома не найдено";

	private const string AllUnreadable = "Теневые копии не удалось прочитать (GLOBALROOT недоступен)";

	public static VssResult Build(IReadOnlyList<VssSnapshotInput> inspected, int totalSnapshotCount)
	{
		List<VssSnapshotInput> list = inspected.OrderByDescending((VssSnapshotInput s) => s.InstallDate ?? DateTimeOffset.MinValue).ToList();
		if (totalSnapshotCount == 0)
		{
			return new VssResult
			{
				Available = true,
				Reason = "Теневых копий тома не найдено",
				SnapshotCount = 0,
				SnapshotsInspected = 0
			};
		}
		Dictionary<string, Dictionary<string, List<DateTimeOffset>>> dictionary = new Dictionary<string, Dictionary<string, List<DateTimeOffset>>>(StringComparer.Ordinal);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.Ordinal);
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>(StringComparer.Ordinal);
		List<VssSnapshotSummary> list2 = new List<VssSnapshotSummary>(list.Count);
		int num = 0;
		Dictionary<string, (string Steamid64, DateTimeOffset? Earliest)> dictionary4 = new Dictionary<string, (string, DateTimeOffset?)>(StringComparer.Ordinal);
		foreach (VssSnapshotInput item in list)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (VssArtifactHit hit in item.Hits)
			{
				if (!string.IsNullOrEmpty(hit.Steamid64) && !(hit.Steamid64 == "0"))
				{
					hashSet.Add(hit.Steamid64);
					if (!dictionary.TryGetValue(hit.Steamid64, out var value))
					{
						value = (dictionary[hit.Steamid64] = new Dictionary<string, List<DateTimeOffset>>(StringComparer.Ordinal));
					}
					if (!value.TryGetValue(hit.Artifact, out var value2))
					{
						value2 = (value[hit.Artifact] = new List<DateTimeOffset>());
					}
					DateTimeOffset? installDate = item.InstallDate;
					if (installDate.HasValue)
					{
						DateTimeOffset valueOrDefault = installDate.GetValueOrDefault();
						value2.Add(valueOrDefault);
					}
					if (!string.IsNullOrEmpty(hit.AccountName) && string.IsNullOrEmpty(dictionary2.GetValueOrDefault(hit.Steamid64)))
					{
						dictionary2[hit.Steamid64] = hit.AccountName;
					}
					if (!string.IsNullOrEmpty(hit.PersonaName) && string.IsNullOrEmpty(dictionary3.GetValueOrDefault(hit.Steamid64)))
					{
						dictionary3[hit.Steamid64] = hit.PersonaName;
					}
				}
			}
			foreach (VssUserdataNoStructure item2 in item.UserdataNoStructure)
			{
				if (string.IsNullOrEmpty(item2.Accountid))
				{
					continue;
				}
				DateTimeOffset? installDate2 = item.InstallDate;
				if (dictionary4.TryGetValue(item2.Accountid, out var value3))
				{
					if (!installDate2.HasValue)
					{
						continue;
					}
					DateTimeOffset valueOrDefault2 = installDate2.GetValueOrDefault();
					DateTimeOffset? installDate = value3.Item2;
					if (installDate.HasValue)
					{
						DateTimeOffset value4 = valueOrDefault2;
						installDate = value3.Item2;
						if (!(value4 < installDate))
						{
							continue;
						}
					}
					dictionary4[item2.Accountid] = (value3.Steamid64, valueOrDefault2);
				}
				else
				{
					dictionary4[item2.Accountid] = (item2.Steamid64, installDate2);
				}
			}
			if (item.Hits.Count > 0)
			{
				num++;
			}
			list2.Add(new VssSnapshotSummary
			{
				InstallDate = item.InstallDate,
				DeviceObject = item.DeviceObject,
				ConfigVdfPresent = item.ConfigVdfPresent,
				LoginUsersPresent = item.LoginUsersPresent,
				UserdataDirCount = item.UserdataDirCount,
				AccountCount = hashSet.Count,
				OpenError = item.OpenError
			});
		}
		Dictionary<string, VssAccount> dictionary6 = new Dictionary<string, VssAccount>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, Dictionary<string, List<DateTimeOffset>>> item3 in dictionary)
		{
			item3.Deconstruct(out var key, out var value5);
			string key2 = key;
			List<string> sources = (from kv in value5.OrderBy<KeyValuePair<string, List<DateTimeOffset>>, string>((KeyValuePair<string, List<DateTimeOffset>> kv) => kv.Key, StringComparer.Ordinal)
				select SourceLabel(kv.Key, kv.Value)).ToList();
			dictionary6[key2] = new VssAccount
			{
				Sources = sources,
				AccountName = dictionary2.GetValueOrDefault(key2),
				PersonaName = dictionary3.GetValueOrDefault(key2)
			};
		}
		List<DateTimeOffset> list4 = (from s in list
			select s.InstallDate into d
			where d.HasValue
			select d.Value).ToList();
		string reason = null;
		if (num == 0 && list.All((VssSnapshotInput s) => s.OpenError != null) && list.Count > 0)
		{
			reason = "Теневые копии не удалось прочитать (GLOBALROOT недоступен)";
		}
		return new VssResult
		{
			Available = true,
			Reason = reason,
			SnapshotCount = totalSnapshotCount,
			SnapshotsInspected = list.Count,
			Earliest = ((list4.Count > 0) ? new DateTimeOffset?(list4.Min()) : null),
			Latest = ((list4.Count > 0) ? new DateTimeOffset?(list4.Max()) : null),
			Accounts = dictionary6,
			Snapshots = list2,
			UserdataNoStructure = (from kv in dictionary4.OrderBy<KeyValuePair<string, (string Steamid64, DateTimeOffset? Earliest)>, string>((KeyValuePair<string, (string Steamid64, DateTimeOffset? Earliest)> kv) => kv.Key, StringComparer.Ordinal)
				select new VssUserdataNoStructure
				{
					Accountid = kv.Key,
					Steamid64 = kv.Value.Steamid64,
					ShadowEarliest = kv.Value.Earliest
				}).ToList()
		};
	}

	private static string SourceLabel(string artifact, List<DateTimeOffset> dates)
	{
		List<DateTimeOffset> list = dates.OrderBy((DateTimeOffset d) => d).ToList();
		if (list.Count == 0)
		{
			return artifact + " (теневая копия)";
		}
		DateTimeOffset d2 = list[0];
		DateTimeOffset d3 = list[list.Count - 1];
		if (list.Count == 1 || d2.UtcDateTime.Date == d3.UtcDateTime.Date)
		{
			return artifact + " (теневая копия " + Day(d2) + ")";
		}
		return $"{artifact} (теневые копии {Day(d2)}…{Day(d3)}, {list.Count})";
	}

	private static string Day(DateTimeOffset d)
	{
		return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	}
}
