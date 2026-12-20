using System;
using System.Collections.Generic;
using System.Linq;

namespace MRCheck.Core.Collectors.Pca;

public static class Pca
{
	public const string PresencePresent = "present";

	public const string PresenceAbsent = "absent";

	public const string PresenceVolumeUnavailable = "volume_unavailable";

	public static readonly IReadOnlyList<string> DefaultNoiseFilters = new string[1] { "\\windows\\" };

	public const string SelfNamePrefix = "mrcheck";

	public static PcaResult Build(IReadOnlyList<PcaRawRow> rows, IReadOnlyList<string>? noiseFilters, string? selfFileName, Func<string, string> presence, char systemDriveLetter = 'c')
	{
		List<string> source = (from f in (noiseFilters != null && noiseFilters.Count > 0) ? noiseFilters : DefaultNoiseFilters
			where !string.IsNullOrWhiteSpace(f)
			select f.ToLowerInvariant()).ToList();
		string text = (string.IsNullOrWhiteSpace(selfFileName) ? null : selfFileName.Trim().ToLowerInvariant());
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		List<PcaEntry> list = new List<PcaEntry>(rows.Count);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (PcaRawRow row in rows)
		{
			if (string.IsNullOrWhiteSpace(row.Path))
			{
				continue;
			}
			string text2 = Norm(row.Path);
			if (hashSet.Add(text2))
			{
				string text3 = Basename(row.Path);
				string text4 = text3.ToLowerInvariant();
				bool flag = (text != null && text4 == text) || text4.StartsWith("mrcheck", StringComparison.Ordinal);
				string text5 = presence(text2);
				if (text5 == "absent")
				{
					num2++;
				}
				else if (text5 == "volume_unavailable")
				{
					num3++;
				}
				bool flag2 = false;
				string hiddenReason = null;
				if (!flag && text5 == "present" && source.Any(text2.Contains))
				{
					flag2 = true;
					hiddenReason = "система";
				}
				if (flag2)
				{
					num++;
				}
				list.Add(new PcaEntry
				{
					Path = row.Path,
					FileName = text3,
					Presence = text5,
					OnSystemDrive = (text2.Length > 1 && text2[1] == ':' && char.ToLowerInvariant(text2[0]) == char.ToLowerInvariant(systemDriveLetter)),
					Hidden = flag2,
					HiddenReason = hiddenReason,
					IsSelf = flag
				});
			}
		}
		List<PcaEntry> list2 = list.OrderBy((PcaEntry e) => PresenceRank(e.Presence)).ThenBy<PcaEntry, string>((PcaEntry e) => e.Path, StringComparer.OrdinalIgnoreCase).ToList();
		return new PcaResult
		{
			Available = true,
			Reason = null,
			Total = list2.Count,
			HiddenCount = num,
			AbsentCount = num2,
			VolumeUnavailableCount = num3,
			Entries = list2
		};
	}

	private static int PresenceRank(string presence)
	{
		if (!(presence == "absent"))
		{
			if (presence == "volume_unavailable")
			{
				return 1;
			}
			return 2;
		}
		return 0;
	}

	private static string Norm(string p)
	{
		p = p.Trim().ToLowerInvariant().Replace('/', '\\');
		if (p.StartsWith("\\\\?\\", StringComparison.Ordinal))
		{
			string text = p;
			p = text.Substring(4, text.Length - 4);
		}
		if (p.StartsWith("\\??\\", StringComparison.Ordinal))
		{
			string text = p;
			p = text.Substring(4, text.Length - 4);
		}
		while (p.Contains("\\\\", StringComparison.Ordinal))
		{
			p = p.Replace("\\\\", "\\");
		}
		return p;
	}

	private static string Basename(string path)
	{
		string text = path.Replace('/', '\\').TrimEnd('\\');
		int num = text.LastIndexOf('\\');
		if (num < 0)
		{
			return text;
		}
		string text2 = text;
		int num2 = num + 1;
		return text2.Substring(num2, text2.Length - num2);
	}
}
