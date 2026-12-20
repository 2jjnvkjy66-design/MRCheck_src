using System;
using System.Collections.Generic;
using System.Linq;
using MRCheck.Core.Collectors.Downloads;
using MRCheck.Core.Signing;

namespace MRCheck.Core.Collectors.Amcache;

public static class Amcache
{
	public const string PresencePresent = "present";

	public const string PresenceAbsent = "absent";

	public const string PresenceVolumeUnavailable = "volume_unavailable";

	public static readonly IReadOnlyList<string> DefaultNoiseFilters = new string[4] { "\\program files\\", "\\program files (x86)\\", "\\windows\\", "\\windowsapps\\" };

	private const int MaxUnsignedDriversListed = 60;

	public static readonly IReadOnlyList<string> DefaultSignatureUserPathMarkers = new string[8] { "\\downloads\\", "\\desktop\\", "\\temp\\", "\\tmp\\", "\\appdata\\local\\temp\\", "\\appdata\\roaming\\", "\\appdata\\local\\", "\\users\\public\\" };

	public static AmcacheResult Build(IReadOnlyList<AmcacheRawFile> files, IReadOnlyList<AmcacheRawDriver> drivers, IReadOnlyList<string>? noiseFilters, string? selfFileName, string? systemDrive, Func<string, string>? presence = null, int groupMinFiles = 3)
	{
		List<string> source = (from f in (noiseFilters != null && noiseFilters.Count > 0) ? noiseFilters : DefaultNoiseFilters
			select f.ToLowerInvariant() into f
			where f.Length > 0
			select f).ToList();
		string text = (string.IsNullOrEmpty(systemDrive) ? "c" : systemDrive.TrimEnd(':', '\\').ToLowerInvariant());
		string text2 = (string.IsNullOrEmpty(selfFileName) ? null : selfFileName);
		Dictionary<string, AmcacheRawFile> dictionary = new Dictionary<string, AmcacheRawFile>(StringComparer.OrdinalIgnoreCase);
		foreach (AmcacheRawFile file in files)
		{
			if (file.SeenUtc.HasValue)
			{
				string text3 = file.Path ?? "";
				if (text3.Length != 0 && (!dictionary.TryGetValue(text3, out var value) || (file.SeenUtc ?? DateTime.MinValue) > (value.SeenUtc ?? DateTime.MinValue)))
				{
					dictionary[text3] = file;
				}
			}
		}
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (AmcacheRawFile value3 in dictionary.Values)
		{
			dictionary2[value3.Path] = presence?.Invoke(value3.Path) ?? "present";
		}
		int num = ((groupMinFiles < 2) ? 2 : groupMinFiles);
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (AmcacheRawFile value4 in dictionary.Values)
		{
			if (dictionary2[value4.Path] == "present")
			{
				string key = ParentFolder(value4.Path);
				dictionary3[key] = dictionary3.GetValueOrDefault(key) + 1;
			}
		}
		List<AmcacheFile> list = new List<AmcacheFile>(dictionary.Count);
		DateTimeOffset? dateTimeOffset = null;
		DateTimeOffset? dateTimeOffset2 = null;
		using (Dictionary<string, AmcacheRawFile>.ValueCollection.Enumerator enumerator2 = dictionary.Values.GetEnumerator())
		{
			AmcacheRawFile current4;
			DateTimeOffset dateTimeOffset3;
			string lowPath;
			string text4;
			bool flag;
			bool onSystemDrive;
			string text5;
			bool flag2;
			bool flag3;
			string text6;
			string groupKey;
			for (; enumerator2.MoveNext(); lowPath = current4.Path.ToLowerInvariant(), text4 = ExtractFileName(current4.Path), flag = text2 != null && string.Equals(text4, text2, StringComparison.OrdinalIgnoreCase), onSystemDrive = lowPath.Length > 1 && lowPath[1] == ':' && lowPath[0] == text[0], text5 = dictionary2[current4.Path], flag2 = source.Any((string flt) => lowPath.Contains(flt, StringComparison.Ordinal)), flag3 = !flag && text5 == "present" && flag2, text6 = ParentFolder(current4.Path), groupKey = ((text5 == "present" && dictionary3.GetValueOrDefault(text6) >= num && IsGroupableLocation(text6)) ? text6 : null), list.Add(new AmcacheFile
			{
				Path = current4.Path,
				FileName = text4,
				Sha1 = (string.IsNullOrEmpty(current4.Sha1) ? null : current4.Sha1),
				Size = current4.Size,
				Publisher = NullIfEmpty(current4.Publisher),
				ProductName = NullIfEmpty(current4.ProductName),
				BinaryType = NullIfEmpty(current4.BinaryType),
				SeenUtc = dateTimeOffset3,
				LinkDateRaw = NullIfEmpty(current4.LinkDateRaw),
				OnSystemDrive = onSystemDrive,
				Presence = text5,
				GroupKey = groupKey,
				Hidden = flag3,
				HiddenReason = (flag3 ? "вендорский файл (Program Files/Windows)" : null),
				IsSelf = flag
			}))
			{
				current4 = enumerator2.Current;
				dateTimeOffset3 = new DateTimeOffset(DateTime.SpecifyKind(current4.SeenUtc.Value, DateTimeKind.Utc));
				if (dateTimeOffset.HasValue)
				{
					DateTimeOffset value2 = dateTimeOffset3;
					DateTimeOffset? dateTimeOffset4 = dateTimeOffset;
					if (!(value2 < dateTimeOffset4))
					{
						goto IL_02e1;
					}
				}
				dateTimeOffset = dateTimeOffset3;
				goto IL_02e1;
				IL_02e1:
				if (dateTimeOffset2.HasValue)
				{
					DateTimeOffset value2 = dateTimeOffset3;
					DateTimeOffset? dateTimeOffset4 = dateTimeOffset2;
					if (!(value2 > dateTimeOffset4))
					{
						continue;
					}
				}
				dateTimeOffset2 = dateTimeOffset3;
			}
		}
		list = (from f in list
			orderby f.SeenUtc descending, PresenceRank(f.Presence)
			select f).ThenBy<AmcacheFile, string>((AmcacheFile f) => f.Path, StringComparer.OrdinalIgnoreCase).ToList();
		List<AmcacheDriver> list2 = drivers.Where((AmcacheRawDriver d) => d.Signed == false).Select(delegate(AmcacheRawDriver d)
		{
			AmcacheDriver obj = new AmcacheDriver
			{
				Name = d.Name,
				KernelMode = d.KernelMode,
				Company = NullIfEmpty(d.Company),
				Version = NullIfEmpty(d.Version)
			};
			DateTime? seenUtc = d.SeenUtc;
			DateTimeOffset? seenUtc2;
			if (seenUtc.HasValue)
			{
				DateTime valueOrDefault = seenUtc.GetValueOrDefault();
				seenUtc2 = new DateTimeOffset(DateTime.SpecifyKind(valueOrDefault, DateTimeKind.Utc));
			}
			else
			{
				seenUtc2 = null;
			}
			obj.SeenUtc = seenUtc2;
			return obj;
		}).ToList();
		return new AmcacheResult
		{
			Available = true,
			HistoryEarliest = dateTimeOffset,
			HistoryLatest = dateTimeOffset2,
			Total = list.Count,
			HiddenCount = list.Count((AmcacheFile f) => f.Hidden),
			AbsentCount = list.Count((AmcacheFile f) => f.Presence == "absent"),
			VolumeUnavailableCount = list.Count((AmcacheFile f) => f.Presence == "volume_unavailable"),
			Files = list,
			DriversTotal = drivers.Count,
			DriversUnsigned = list2.Count,
			UnsignedDrivers = list2.Take(60).ToList()
		};
	}

	public static AmcacheResult AttachSignatures(AmcacheResult result, IReadOnlyList<string>? userPathMarkers, int maxFiles, Func<string, SignatureInfo?> verify)
	{
		if (!result.Available || result.Files.Count == 0 || maxFiles <= 0)
		{
			return result;
		}
		List<string> markers = (from m in (userPathMarkers != null && userPathMarkers.Count > 0) ? userPathMarkers : DefaultSignatureUserPathMarkers
			select m.ToLowerInvariant() into m
			where m.Length > 0
			select m).ToList();
		List<AmcacheFile> list = (from f in result.Files
			where f.Presence == "present" && IsUserPath(f.Path, markers) && DownloadsClassifier.IsSignatureEligible(f.FileName)
			orderby SignaturePriority.LocationTier(f.Path), f.Size
			select f).ThenBy<AmcacheFile, string>((AmcacheFile f) => f.Path, StringComparer.OrdinalIgnoreCase).ToList();
		Dictionary<string, SignatureInfo> sigByPath = new Dictionary<string, SignatureInfo>(StringComparer.OrdinalIgnoreCase);
		int num = 0;
		int num2 = 0;
		foreach (AmcacheFile item in list)
		{
			if (num2 >= maxFiles)
			{
				break;
			}
			num2++;
			SignatureInfo signatureInfo = verify(item.Path);
			if ((object)signatureInfo != null)
			{
				sigByPath[item.Path] = signatureInfo;
				bool flag;
				switch (signatureInfo.State)
				{
				case "verified":
				case "unverified":
				case "unsigned":
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				if (flag)
				{
					num++;
				}
			}
		}
		SignatureInfo value;
		List<AmcacheFile> files = result.Files.Select((AmcacheFile f) => (!sigByPath.TryGetValue(f.Path, out value)) ? f : f with
		{
			Signature = value
		}).ToList();
		return result with
		{
			Files = files,
			SignaturesChecked = num,
			SignaturesTruncated = (list.Count > maxFiles)
		};
	}

	private static bool IsUserPath(string path, IReadOnlyList<string> markers)
	{
		string text = path.ToLowerInvariant();
		foreach (string marker in markers)
		{
			if (text.Contains(marker, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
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

	private static string ParentFolder(string path)
	{
		int num = path.LastIndexOf('\\');
		if (num < 0)
		{
			return path;
		}
		return path.Substring(0, num + 1);
	}

	private static bool IsGroupableLocation(string folder)
	{
		string text = folder.ToLowerInvariant();
		if (text.Length <= 3)
		{
			return false;
		}
		if (!text.Contains("\\downloads\\") && !text.Contains("\\desktop\\") && !text.Contains("\\temp\\"))
		{
			return !text.Contains("\\tmp\\");
		}
		return false;
	}

	private static string ExtractFileName(string path)
	{
		int num = path.LastIndexOfAny(new char[2] { '\\', '/' });
		if (num < 0 || num >= path.Length - 1)
		{
			return path;
		}
		int num2 = num + 1;
		return path.Substring(num2, path.Length - num2);
	}

	private static string? NullIfEmpty(string? s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s;
		}
		return null;
	}
}
