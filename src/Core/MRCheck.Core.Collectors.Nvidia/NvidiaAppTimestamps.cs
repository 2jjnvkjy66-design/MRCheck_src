using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace MRCheck.Core.Collectors.Nvidia;

public static class NvidiaAppTimestamps
{
	public sealed record RawRecord(string Path, long FileTime, int Flag, bool TimeValid);

	public const string FileName = "nvAppTimestamps";

	public static readonly IReadOnlyList<string> DefaultNoiseFilters = new string[2] { "/windows/", "_cw5n1h2txyewy" };

	private static readonly Regex UserProfilePath = new Regex("[:/]users/([^/]+)/", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public static IReadOnlyList<RawRecord>? Parse(byte[] bytes)
	{
		if (bytes.Length < 4 || bytes[0] != 1 || bytes[1] != 0)
		{
			return null;
		}
		List<RawRecord> list = new List<RawRecord>();
		int num = 4;
		while (num + 12 <= bytes.Length)
		{
			num += 2;
			int num2 = num;
			for (; num + 1 < bytes.Length && (bytes[num] != 0 || bytes[num + 1] != 0); num += 2)
			{
			}
			if (num + 1 >= bytes.Length)
			{
				break;
			}
			string @string = Encoding.Unicode.GetString(bytes, num2, num - num2);
			num += 2;
			if (num + 8 > bytes.Length)
			{
				break;
			}
			long fileTime = BitConverter.ToInt64(bytes, num);
			num += 8;
			int flag = 0;
			if (num + 2 <= bytes.Length)
			{
				flag = BitConverter.ToUInt16(bytes, num);
				num += 2;
			}
			if (@string.Length != 0)
			{
				list.Add(new RawRecord(@string, fileTime, flag, IsPlausibleFileTime(fileTime)));
			}
		}
		return list;
	}

	public static NvidiaAppTimestampsResult Build(IReadOnlyList<RawRecord> raw, IReadOnlyList<string>? noiseFilters, string? selfPath, string? currentUser)
	{
		List<string> source = (from f in (noiseFilters != null && noiseFilters.Count > 0) ? noiseFilters : DefaultNoiseFilters
			where !string.IsNullOrWhiteSpace(f)
			select f.ToLowerInvariant()).ToList();
		string text = (string.IsNullOrEmpty(selfPath) ? null : Path.GetFileName(selfPath).ToLowerInvariant());
		string text2 = (string.IsNullOrWhiteSpace(currentUser) ? null : currentUser.Trim());
		List<NvidiaAppEntry> list = new List<NvidiaAppEntry>();
		int num = 0;
		int num2 = 0;
		foreach (RawRecord item in raw)
		{
			if (!item.TimeValid)
			{
				num++;
				continue;
			}
			string text3 = item.Path.ToLowerInvariant();
			bool flag = text != null && Basename(text3) == text;
			bool flag2 = false;
			string hiddenReason = null;
			if (!flag)
			{
				if (source.Any(text3.Contains))
				{
					flag2 = true;
					hiddenReason = "система";
				}
				else if (text2 != null && IsForeignProfile(text3, text2))
				{
					flag2 = true;
					hiddenReason = "другой профиль Windows";
				}
			}
			if (flag2)
			{
				num2++;
			}
			list.Add(new NvidiaAppEntry
			{
				Path = item.Path,
				GraphicsAt = new DateTimeOffset(DateTime.FromFileTimeUtc(item.FileTime), TimeSpan.Zero),
				Flag = item.Flag,
				Hidden = flag2,
				HiddenReason = hiddenReason,
				IsSelf = flag
			});
		}
		List<NvidiaAppEntry> list2 = list.OrderByDescending((NvidiaAppEntry e) => e.GraphicsAt ?? DateTimeOffset.MinValue).ThenBy<NvidiaAppEntry, string>((NvidiaAppEntry e) => e.Path, StringComparer.Ordinal).ToList();
		return new NvidiaAppTimestampsResult
		{
			Available = true,
			Reason = null,
			Total = list2.Count,
			HiddenCount = num2,
			MalformedCount = num,
			Entries = list2
		};
	}

	private static bool IsForeignProfile(string lowerPath, string currentUser)
	{
		Match match = UserProfilePath.Match(lowerPath);
		if (match.Success)
		{
			return !string.Equals(match.Groups[1].Value, currentUser, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static string Basename(string path)
	{
		int num = path.LastIndexOfAny(new char[2] { '/', '\\' });
		if (num < 0)
		{
			return path;
		}
		int num2 = num + 1;
		return path.Substring(num2, path.Length - num2);
	}

	private static bool IsPlausibleFileTime(long fileTime)
	{
		if (fileTime <= 0)
		{
			return false;
		}
		try
		{
			int year = DateTime.FromFileTimeUtc(fileTime).Year;
			return year >= 2000 && year <= 2100;
		}
		catch
		{
			return false;
		}
	}
}
