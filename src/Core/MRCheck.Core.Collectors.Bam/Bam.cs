using System;
using System.Collections.Generic;
using System.Linq;

namespace MRCheck.Core.Collectors.Bam;

public static class Bam
{
	private enum BucketKind
	{
		Own,
		Human,
		System
	}

	private sealed class Group
	{
		public string RawPath { get; }

		public string Sid { get; }

		public BucketKind Kind { get; }

		public DateTimeOffset LastRun { get; set; } = DateTimeOffset.MinValue;


		public Group(string rawPath, string sid, BucketKind kind)
		{
			RawPath = rawPath;
			Sid = sid;
			Kind = kind;
		}
	}

	public static readonly IReadOnlyList<string> DefaultNoiseFilters = new string[2] { "\\windows\\", "/windows/" };

	public static BamResult Build(IReadOnlyList<BamRawRow> rows, string? currentUserSid, IReadOnlyList<string>? noiseFilters, string? selfFileName, IReadOnlyDictionary<string, string>? deviceMap, bool damPresent)
	{
		List<string> source = (from f in (noiseFilters != null && noiseFilters.Count > 0) ? noiseFilters : DefaultNoiseFilters
			where !string.IsNullOrWhiteSpace(f)
			select f.ToLowerInvariant()).ToList();
		IReadOnlyDictionary<string, string> map = deviceMap ?? new Dictionary<string, string>();
		string text = (string.IsNullOrWhiteSpace(selfFileName) ? null : selfFileName.Trim().ToLowerInvariant());
		string text2 = (string.IsNullOrWhiteSpace(currentUserSid) ? null : currentUserSid.Trim());
		Dictionary<(string, string), Group> dictionary = new Dictionary<(string, string), Group>();
		DateTimeOffset? dateTimeOffset = null;
		DateTimeOffset? dateTimeOffset2 = null;
		foreach (BamRawRow row in rows)
		{
			DateTimeOffset dateTimeOffset3 = new DateTimeOffset(DateTime.SpecifyKind(row.LastRunUtc, DateTimeKind.Utc));
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset value = dateTimeOffset3;
				DateTimeOffset? dateTimeOffset4 = dateTimeOffset;
				if (!(value < dateTimeOffset4))
				{
					goto IL_010e;
				}
			}
			dateTimeOffset = dateTimeOffset3;
			goto IL_010e;
			IL_0144:
			BucketKind bucketKind = BucketOf(row.UserSid, text2);
			string item = bucketKind switch
			{
				BucketKind.System => "\0system", 
				BucketKind.Human => "\0human", 
				_ => row.UserSid, 
			};
			(string, string) key = (row.AppPath.ToLowerInvariant(), item);
			if (!dictionary.TryGetValue(key, out var value2))
			{
				value2 = (dictionary[key] = new Group(row.AppPath, row.UserSid, bucketKind));
			}
			if (dateTimeOffset3 > value2.LastRun)
			{
				value2.LastRun = dateTimeOffset3;
			}
			continue;
			IL_010e:
			if (dateTimeOffset2.HasValue)
			{
				DateTimeOffset value = dateTimeOffset3;
				DateTimeOffset? dateTimeOffset4 = dateTimeOffset2;
				if (!(value > dateTimeOffset4))
				{
					goto IL_0144;
				}
			}
			dateTimeOffset2 = dateTimeOffset3;
			goto IL_0144;
		}
		List<BamEntry> list = new List<BamEntry>(dictionary.Count);
		int num = 0;
		foreach (Group value3 in dictionary.Values)
		{
			(string Path, bool Mapped) tuple = MapPath(value3.RawPath, map);
			string item2 = tuple.Path;
			bool item3 = tuple.Mapped;
			string text3 = Basename(value3.RawPath);
			bool flag = value3.Kind == BucketKind.Own && text != null && text3.ToLowerInvariant() == text;
			bool flag2 = false;
			string hiddenReason = null;
			if (value3.Kind == BucketKind.System)
			{
				flag2 = true;
				hiddenReason = "системная учётная запись";
			}
			else if (value3.Kind == BucketKind.Human)
			{
				flag2 = true;
				hiddenReason = "другой профиль Windows";
			}
			else if (!flag && HasPath(value3.RawPath) && source.Any(value3.RawPath.ToLowerInvariant().Contains))
			{
				flag2 = true;
				hiddenReason = "система";
			}
			if (flag2)
			{
				num++;
			}
			List<BamEntry> list2 = list;
			BamEntry bamEntry = new BamEntry();
			bamEntry.Path = item2;
			bamEntry.PathMapped = item3;
			bamEntry.FileName = text3;
			BamEntry bamEntry2 = bamEntry;
			bamEntry2.UserSid = value3.Kind switch
			{
				BucketKind.System => "системные учётные записи", 
				BucketKind.Human => "другие профили Windows", 
				_ => value3.Sid, 
			};
			bamEntry.LastRun = value3.LastRun;
			bamEntry.Hidden = flag2;
			bamEntry.HiddenReason = hiddenReason;
			bamEntry.IsSelf = flag;
			list2.Add(bamEntry);
		}
		List<BamEntry> list3 = list.OrderByDescending((BamEntry e) => e.LastRun).ThenBy<BamEntry, string>((BamEntry e) => e.Path, StringComparer.OrdinalIgnoreCase).ToList();
		return new BamResult
		{
			Available = true,
			Reason = null,
			CurrentUserSid = text2,
			DamPresent = damPresent,
			HistoryEarliest = dateTimeOffset,
			HistoryLatest = dateTimeOffset2,
			TotalEntries = list3.Count,
			HiddenEntries = num,
			Entries = list3
		};
	}

	private static BucketKind BucketOf(string sid, string? currentSid)
	{
		if (currentSid == null)
		{
			return BucketKind.Own;
		}
		if (string.Equals(sid, currentSid, StringComparison.OrdinalIgnoreCase))
		{
			return BucketKind.Own;
		}
		if (!WellKnownSid(sid))
		{
			return BucketKind.Human;
		}
		return BucketKind.System;
	}

	private static (string Path, bool Mapped) MapPath(string raw, IReadOnlyDictionary<string, string> map)
	{
		if (map.Count == 0)
		{
			return (Path: raw, Mapped: false);
		}
		string text = raw.Replace('/', '\\').ToLowerInvariant();
		string text2 = null;
		foreach (string key in map.Keys)
		{
			if (text.StartsWith(key, StringComparison.Ordinal) && (text.Length <= key.Length || text[key.Length] == '\\') && (text2 == null || key.Length > text2.Length))
			{
				text2 = key;
			}
		}
		if (text2 == null)
		{
			return (Path: raw, Mapped: false);
		}
		string text3 = raw.Replace('/', '\\').Substring(text2.Length).TrimStart('\\');
		string text4 = map[text2];
		return (Path: (text3.Length > 0) ? (text4 + "\\" + text3) : text4, Mapped: true);
	}

	private static bool HasPath(string p)
	{
		if (!p.Contains('\\'))
		{
			return p.Contains('/');
		}
		return true;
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

	private static bool WellKnownSid(string sid)
	{
		if (string.IsNullOrEmpty(sid))
		{
			return true;
		}
		bool flag;
		switch (sid)
		{
		case "S-1-5-18":
		case "S-1-5-19":
		case "S-1-5-20":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return true;
		}
		if (sid.StartsWith("S-1-5-5-", StringComparison.Ordinal))
		{
			return true;
		}
		if (sid.StartsWith("S-1-5-80", StringComparison.Ordinal))
		{
			return true;
		}
		if (sid.StartsWith("S-1-5-90", StringComparison.Ordinal))
		{
			return true;
		}
		if (sid.StartsWith("S-1-5-96", StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}
}
