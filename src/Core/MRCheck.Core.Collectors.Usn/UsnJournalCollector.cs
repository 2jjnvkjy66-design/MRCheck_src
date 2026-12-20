using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.Usn;

[SupportedOSPlatform("windows")]
public sealed class UsnJournalCollector : IArtifactCollector
{
	private static readonly string[] DefaultFilters = new string[3] { "loginusers.vdf", "config.vdf", "ssfn" };

	private const int DefaultBudgetMs = 20000;

	public string TaskId => "usn_journal";

	public object Collect(CollectionContext context)
	{
		IReadOnlyList<string> stringList = TaskParamsReader.GetStringList(context.TaskParams, "name_filters");
		IReadOnlyList<string> readOnlyList;
		if (stringList == null || stringList.Count <= 0)
		{
			IReadOnlyList<string> usnNameFilters = context.UsnNameFilters;
			if (usnNameFilters == null || usnNameFilters.Count <= 0)
			{
				IReadOnlyList<string> defaultFilters = DefaultFilters;
				readOnlyList = defaultFilters;
			}
			else
			{
				readOnlyList = usnNameFilters;
			}
		}
		else
		{
			readOnlyList = stringList;
		}
		IReadOnlyList<string> nameFilters = readOnlyList;
		string text = TaskParamsReader.GetString(context.TaskParams, "volume") ?? context.UsnVolumeLetter;
		SteamDirRefs steamDirRefs = ResolveSteamDirs(context.SteamPath, text);
		long? @long = TaskParamsReader.GetLong(context.TaskParams, "time_budget_ms");
		long num;
		if (@long.HasValue)
		{
			long valueOrDefault = @long.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				num = valueOrDefault;
				goto IL_009d;
			}
		}
		num = 20000L;
		goto IL_009d;
		IL_009d:
		long num2 = num;
		try
		{
			UsnJournalReader.ScanOutcome scanOutcome = UsnJournalReader.ScanEvents(text, nameFilters, steamDirRefs, TimeSpan.FromMilliseconds(num2), 8388608L);
			return UsnDeletions.Build(scanOutcome.Hits, scanOutcome.Meta, DateTimeOffset.UtcNow, scanOutcome.DeletedAccountDirs, scanOutcome.Scan)with
			{
				SteamDirsResolved = steamDirRefs.Resolved,
				DroppedOutsideSteam = scanOutcome.DroppedOutsideSteam
			};
		}
		catch (Exception ex)
		{
			return new UsnJournalResult
			{
				Available = false,
				Error = ex.Message
			};
		}
	}

	private static SteamDirRefs ResolveSteamDirs(string? steamPath, string volumeLetter)
	{
		if (string.IsNullOrEmpty(steamPath) || !Directory.Exists(steamPath))
		{
			return SteamDirRefs.None;
		}
		string pathRoot = Path.GetPathRoot(Path.GetFullPath(steamPath));
		if (!string.Equals((pathRoot != null && pathRoot.Length > 0) ? pathRoot[0].ToString() : null, volumeLetter, StringComparison.OrdinalIgnoreCase))
		{
			return SteamDirRefs.None;
		}
		HashSet<ulong> dirs = new HashSet<ulong>();
		Add(steamPath);
		Add(Path.Combine(steamPath, "config"));
		string text = Path.Combine(steamPath, "userdata");
		Add(text);
		try
		{
			if (Directory.Exists(text))
			{
				foreach (string item in Directory.EnumerateDirectories(text))
				{
					Add(Path.Combine(item, "config"));
				}
			}
		}
		catch (Exception)
		{
		}
		return new SteamDirRefs
		{
			Dirs = dirs,
			Userdata = ResolveUserdataFrn(steamPath, volumeLetter)
		};
		void Add(string dir)
		{
			if (Directory.Exists(dir))
			{
				ulong? num = UsnJournalReader.TryGetFileReferenceNumber(dir);
				if (num.HasValue)
				{
					ulong valueOrDefault = num.GetValueOrDefault();
					if (valueOrDefault != 0L)
					{
						dirs.Add(valueOrDefault);
					}
				}
			}
		}
	}

	private static ulong? ResolveUserdataFrn(string? steamPath, string volumeLetter)
	{
		if (string.IsNullOrEmpty(steamPath))
		{
			return null;
		}
		string text = Path.Combine(steamPath, "userdata");
		if (!Directory.Exists(text))
		{
			return null;
		}
		string pathRoot = Path.GetPathRoot(Path.GetFullPath(text));
		if (!string.Equals((pathRoot != null && pathRoot.Length > 0) ? pathRoot[0].ToString() : null, volumeLetter, StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return UsnJournalReader.TryGetFileReferenceNumber(text);
	}
}
