using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MRCheck.Core.Native;
using MRCheck.Core.Steam;

namespace MRCheck.Core.Collectors.Usn;

public static partial class UsnDeletions
{
	[GeneratedRegex("(\\.async\\d+\\.tmp$|~rf[0-9a-f]+\\.tmp$|\\.crash$|\\.bak$)", RegexOptions.IgnoreCase)]
	private static partial Regex NoiseRegex();

	private static bool IsCreation(UsnEvent e)
	{
		if (!e.Reasons.Contains("FILE_CREATE"))
		{
			return e.Reasons.Contains("RENAME_NEW_NAME");
		}
		return true;
	}

	public static UsnJournalResult Build(IReadOnlyList<UsnRecord> rawHits, UsnJournalMeta meta, DateTimeOffset now, IReadOnlyList<UsnRecord>? deletedDirs = null, UsnTailScanResult? scan = null)
	{
		List<UsnRecord> list = rawHits.Where((UsnRecord h) => !NoiseRegex().IsMatch(h.FileName)).ToList();
		List<UsnEvent> source = list.Select(delegate(UsnRecord h)
		{
			UsnEvent obj3 = new UsnEvent
			{
				FileName = h.FileName,
				Reasons = h.Reasons,
				Timestamp = h.Timestamp
			};
			DateTimeOffset? timestamp2 = h.Timestamp;
			double? hoursAgo2;
			if (timestamp2.HasValue)
			{
				DateTimeOffset valueOrDefault3 = timestamp2.GetValueOrDefault();
				hoursAgo2 = Math.Round((now - valueOrDefault3).TotalHours, 2);
			}
			else
			{
				hoursAgo2 = null;
			}
			obj3.HoursAgo = hoursAgo2;
			return obj3;
		}).ToList();
		List<UsnEvent> list2 = source.Where(IsCreation).ToList();
		List<UsnEvent> list3 = source.Where((UsnEvent e) => !IsCreation(e)).ToList();
		long result;
		List<UsnDeletedAccountDir> deletedAccountDirs = (from g in (deletedDirs ?? Array.Empty<UsnRecord>()).Where((UsnRecord d) => long.TryParse(d.FileName, out result) && result > 0).GroupBy<UsnRecord, string>((UsnRecord d) => d.FileName, StringComparer.Ordinal)
			select g.OrderByDescending((UsnRecord d) => d.Timestamp).First()).Select(delegate(UsnRecord d)
		{
			UsnDeletedAccountDir obj2 = new UsnDeletedAccountDir
			{
				Accountid = d.FileName,
				Steamid64 = SteamIds.AccountIdToSteamId64(d.FileName),
				Timestamp = d.Timestamp
			};
			DateTimeOffset? timestamp = d.Timestamp;
			double? hoursAgo;
			if (timestamp.HasValue)
			{
				DateTimeOffset valueOrDefault2 = timestamp.GetValueOrDefault();
				hoursAgo = Math.Round((now - valueOrDefault2).TotalHours, 2);
			}
			else
			{
				hoursAgo = null;
			}
			obj2.HoursAgo = hoursAgo;
			return obj2;
		}).OrderBy<UsnDeletedAccountDir, string>((UsnDeletedAccountDir d) => d.Accountid, StringComparer.Ordinal).ToList();
		UsnJournalInfo obj = new UsnJournalInfo
		{
			JournalId = meta.JournalId.ToString(),
			FirstUsn = meta.FirstUsn,
			NextUsn = meta.NextUsn,
			MaxSizeBytes = (long)meta.MaxSizeBytes,
			EarliestRecord = meta.EarliestRecord,
			LatestRecord = meta.LatestRecord
		};
		DateTimeOffset? earliestRecord = meta.EarliestRecord;
		double? coversHours;
		if (earliestRecord.HasValue)
		{
			DateTimeOffset valueOrDefault = earliestRecord.GetValueOrDefault();
			coversHours = Math.Round((now - valueOrDefault).TotalHours, 1);
		}
		else
		{
			coversHours = null;
		}
		obj.CoversHours = coversHours;
		obj.Truncated = scan?.Truncated ?? false;
		obj.TruncationReason = scan?.TruncationReason;
		obj.RecordsScanned = scan?.RecordsScanned ?? 0;
		UsnJournalInfo journal = obj;
		return new UsnJournalResult
		{
			Available = true,
			Journal = journal,
			Deletions = list3,
			Creations = list2,
			DeletedAccountDirs = deletedAccountDirs,
			DeletionCount = list3.Count,
			CreationCount = list2.Count,
			FilteredNoiseCount = rawHits.Count - list.Count
		};
	}
}
