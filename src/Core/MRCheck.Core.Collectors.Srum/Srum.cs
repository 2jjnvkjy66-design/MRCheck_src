using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MRCheck.Core.Collectors.Srum;

public static class Srum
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

		public DateTimeOffset First { get; set; } = DateTimeOffset.MaxValue;


		public DateTimeOffset Last { get; set; } = DateTimeOffset.MinValue;


		public HashSet<DateTime> Days { get; } = new HashSet<DateTime>();


		public bool HasNetwork { get; set; }

		public long TotalSent { get; set; }

		public long TotalRecvd { get; set; }

		public Dictionary<DateTime, (long, long)> DayBytes { get; } = new Dictionary<DateTime, (long, long)>();


		public Group(string rawPath, string sid, BucketKind kind)
		{
			RawPath = rawPath;
			Sid = sid;
			Kind = kind;
		}
	}

	public static readonly IReadOnlyList<string> DefaultNoiseFilters = new string[2] { "\\windows\\", "/windows/" };

	public static SrumResult Build(IReadOnlyList<SrumRawRow> rows, string? currentUserSid, IReadOnlyList<string>? noiseFilters, string? selfFileName, IReadOnlyDictionary<string, string>? deviceMap)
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
		foreach (SrumRawRow row in rows)
		{
			DateTimeOffset dateTimeOffset3 = new DateTimeOffset(DateTime.SpecifyKind(row.TimestampUtc, DateTimeKind.Utc));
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
			if (dateTimeOffset3 < value2.First)
			{
				value2.First = dateTimeOffset3;
			}
			if (dateTimeOffset3 > value2.Last)
			{
				value2.Last = dateTimeOffset3;
			}
			value2.Days.Add(dateTimeOffset3.UtcDateTime.Date);
			if (row.IsNetwork)
			{
				value2.HasNetwork = true;
				value2.TotalSent += row.BytesSent;
				value2.TotalRecvd += row.BytesRecvd;
				DateTime date = dateTimeOffset3.UtcDateTime.Date;
				(long, long) value3;
				(long, long) tuple = (value2.DayBytes.TryGetValue(date, out value3) ? value3 : (0L, 0L));
				value2.DayBytes[date] = (tuple.Item1 + row.BytesSent, tuple.Item2 + row.BytesRecvd);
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
		List<SrumApp> list = new List<SrumApp>(dictionary.Count);
		int num = 0;
		foreach (Group g in dictionary.Values)
		{
			string @object = g.RawPath.ToLowerInvariant();
			(string Path, bool Mapped) tuple2 = MapPath(g.RawPath, map);
			string item2 = tuple2.Path;
			bool item3 = tuple2.Mapped;
			string text3 = Basename(g.RawPath);
			bool flag = g.Kind == BucketKind.Own && text != null && text3.ToLowerInvariant() == text;
			bool flag2 = false;
			string hiddenReason = null;
			if (g.Kind == BucketKind.System)
			{
				flag2 = true;
				hiddenReason = "системная учётная запись";
			}
			else if (g.Kind == BucketKind.Human)
			{
				flag2 = true;
				hiddenReason = "другой профиль Windows";
			}
			else if (!flag)
			{
				if (!HasPath(g.RawPath))
				{
					flag2 = true;
					hiddenReason = "без пути";
				}
				else if (source.Any(@object.Contains))
				{
					flag2 = true;
					hiddenReason = "система";
				}
			}
			if (flag2)
			{
				num++;
			}
			IReadOnlyList<SrumDay> readOnlyList2;
			if (!flag2)
			{
				IReadOnlyList<SrumDay> readOnlyList = g.Days.OrderByDescending((DateTime d) => d).Select(delegate(DateTime d)
				{
					(long, long) value4;
					(long, long) tuple3 = (g.DayBytes.TryGetValue(d, out value4) ? value4 : (0L, 0L));
					return new SrumDay(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), tuple3.Item1, tuple3.Item2);
				}).ToList();
				readOnlyList2 = readOnlyList;
			}
			else
			{
				IReadOnlyList<SrumDay> readOnlyList = Array.Empty<SrumDay>();
				readOnlyList2 = readOnlyList;
			}
			IReadOnlyList<SrumDay> days = readOnlyList2;
			List<SrumApp> list2 = list;
			SrumApp srumApp = new SrumApp();
			srumApp.Path = item2;
			srumApp.PathMapped = item3;
			srumApp.FileName = text3;
			SrumApp srumApp2 = srumApp;
			srumApp2.UserSid = g.Kind switch
			{
				BucketKind.System => "системные учётные записи", 
				BucketKind.Human => "другие профили Windows", 
				_ => g.Sid, 
			};
			srumApp.FirstActive = g.First;
			srumApp.LastActive = g.Last;
			srumApp.ActiveDays = g.Days.Count;
			srumApp.TotalBytesSent = g.TotalSent;
			srumApp.TotalBytesRecvd = g.TotalRecvd;
			srumApp.HasNetwork = g.HasNetwork;
			srumApp.Hidden = flag2;
			srumApp.HiddenReason = hiddenReason;
			srumApp.IsSelf = flag;
			srumApp.Days = days;
			list2.Add(srumApp);
		}
		List<SrumApp> list3 = list.OrderByDescending((SrumApp a) => a.LastActive).ThenBy<SrumApp, string>((SrumApp a) => a.Path, StringComparer.OrdinalIgnoreCase).ToList();
		return new SrumResult
		{
			Available = true,
			Reason = null,
			CurrentUserSid = text2,
			HistoryEarliest = dateTimeOffset,
			HistoryLatest = dateTimeOffset2,
			TotalApps = list3.Count,
			HiddenApps = num,
			Apps = list3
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
		if (sid.StartsWith("uid#", StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}
}
