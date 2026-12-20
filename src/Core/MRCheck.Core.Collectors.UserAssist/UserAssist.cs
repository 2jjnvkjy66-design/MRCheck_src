using System;
using System.Collections.Generic;
using System.Linq;

namespace MRCheck.Core.Collectors.UserAssist;

public static class UserAssist
{
	public static readonly IReadOnlyList<string> DefaultNoiseFilters = new string[1] { "\\windows\\" };

	private static readonly IReadOnlyDictionary<string, string> KnownFolders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["1AC14E77-02E7-4E5D-B744-2EB1AE5198B7"] = "C:\\Windows\\System32",
		["D65231B0-B2F1-4857-A4CE-A8E7C6EA7D27"] = "C:\\Windows\\SysWOW64",
		["F38BF404-1D43-42F2-9305-67DE0B28FC23"] = "C:\\Windows",
		["6D809377-6AF0-444B-8957-A3773F02200E"] = "C:\\Program Files",
		["7C5A40EF-A0FB-4BFC-874A-C0F2E0B9FA8E"] = "C:\\Program Files (x86)"
	};

	public static UserAssistResult Build(IReadOnlyList<UserAssistRawRow> rows, IReadOnlyList<string>? noiseFilters, string? selfFileName)
	{
		List<string> source = (from f in (noiseFilters != null && noiseFilters.Count > 0) ? noiseFilters : DefaultNoiseFilters
			where !string.IsNullOrWhiteSpace(f)
			select f.ToLowerInvariant()).ToList();
		string text = (string.IsNullOrWhiteSpace(selfFileName) ? null : selfFileName.Trim().ToLowerInvariant());
		List<UserAssistEntry> list = new List<UserAssistEntry>(rows.Count);
		int num = 0;
		DateTimeOffset? dateTimeOffset = null;
		DateTimeOffset? dateTimeOffset2 = null;
		foreach (UserAssistRawRow row in rows)
		{
			(string Path, bool Resolved) tuple = ResolvePath(row.Name);
			string item = tuple.Path;
			bool item2 = tuple.Resolved;
			string text2 = Basename(item);
			bool flag = text != null && text2.ToLowerInvariant() == text;
			DateTime? lastRunUtc = row.LastRunUtc;
			DateTimeOffset? obj;
			if (lastRunUtc.HasValue)
			{
				DateTime valueOrDefault = lastRunUtc.GetValueOrDefault();
				obj = new DateTimeOffset(DateTime.SpecifyKind(valueOrDefault, DateTimeKind.Utc));
			}
			else
			{
				obj = null;
			}
			DateTimeOffset? lastRun = obj;
			DateTimeOffset valueOrDefault2;
			if (lastRun.HasValue)
			{
				valueOrDefault2 = lastRun.GetValueOrDefault();
				if (dateTimeOffset.HasValue)
				{
					DateTimeOffset value = valueOrDefault2;
					DateTimeOffset? dateTimeOffset3 = dateTimeOffset;
					if (!(value < dateTimeOffset3))
					{
						goto IL_016b;
					}
				}
				dateTimeOffset = valueOrDefault2;
				goto IL_016b;
			}
			goto IL_01a1;
			IL_016b:
			if (dateTimeOffset2.HasValue)
			{
				DateTimeOffset value = valueOrDefault2;
				DateTimeOffset? dateTimeOffset3 = dateTimeOffset2;
				if (!(value > dateTimeOffset3))
				{
					goto IL_01a1;
				}
			}
			dateTimeOffset2 = valueOrDefault2;
			goto IL_01a1;
			IL_01a1:
			bool flag2 = false;
			string hiddenReason = null;
			if (!flag && source.Any(item.ToLowerInvariant().Contains))
			{
				flag2 = true;
				hiddenReason = "система";
			}
			if (flag2)
			{
				num++;
			}
			list.Add(new UserAssistEntry
			{
				Path = item,
				PathResolved = item2,
				FileName = text2,
				RunCount = row.RunCount,
				LastRun = lastRun,
				IsShortcut = row.IsShortcut,
				Hidden = flag2,
				HiddenReason = hiddenReason,
				IsSelf = flag
			});
		}
		List<UserAssistEntry> list2 = (from e in list
			orderby e.LastRun.HasValue descending, e.LastRun ?? DateTimeOffset.MinValue descending
			select e).ThenBy<UserAssistEntry, string>((UserAssistEntry e) => e.Path, StringComparer.OrdinalIgnoreCase).ToList();
		return new UserAssistResult
		{
			Available = true,
			Reason = null,
			HistoryEarliest = dateTimeOffset,
			HistoryLatest = dateTimeOffset2,
			TotalEntries = list2.Count,
			HiddenEntries = num,
			Entries = list2
		};
	}

	private static (string Path, bool Resolved) ResolvePath(string name)
	{
		if (name.Length < 2 || name[0] != '{')
		{
			return (Path: name, Resolved: false);
		}
		int num = name.IndexOf('}');
		if (num < 0)
		{
			return (Path: name, Resolved: false);
		}
		string key = name.Substring(1, num - 1);
		if (!KnownFolders.TryGetValue(key, out string value))
		{
			return (Path: name, Resolved: false);
		}
		int num2 = num + 1;
		string text = name.Substring(num2, name.Length - num2).TrimStart('\\');
		return (Path: (text.Length > 0) ? (value + "\\" + text) : value, Resolved: true);
	}

	private static string Basename(string path)
	{
		int num = path.Replace('/', '\\').TrimEnd('\\').LastIndexOf('\\');
		if (num < 0)
		{
			return path;
		}
		string text = path.Replace('/', '\\');
		int num2 = num + 1;
		return text.Substring(num2, text.Length - num2);
	}
}
