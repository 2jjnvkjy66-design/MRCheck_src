using System;
using System.Collections.Generic;
using System.Linq;

namespace MRCheck.Core.Native;

public sealed class UsnEventAccumulator
{
	private const uint DeleteMask = 4608u;

	private readonly List<string> _filters;

	private readonly SteamDirRefs _steam;

	private readonly List<UsnRecord> _nameCandidates = new List<UsnRecord>();

	private readonly List<UsnRecord> _deletedAccountDirs = new List<UsnRecord>();

	private readonly List<UsnRecord> _configDirs = new List<UsnRecord>();

	public DateTimeOffset? Earliest { get; private set; }

	public DateTimeOffset? Latest { get; private set; }

	public UsnEventAccumulator(IReadOnlyList<string> nameFilters, SteamDirRefs steam)
	{
		_filters = (from f in nameFilters
			where !string.IsNullOrWhiteSpace(f)
			select f.ToLowerInvariant()).ToList();
		_steam = steam;
	}

	public void Add(UsnRecord rec)
	{
		DateTimeOffset? timestamp = rec.Timestamp;
		DateTimeOffset valueOrDefault;
		if (timestamp.HasValue)
		{
			valueOrDefault = timestamp.GetValueOrDefault();
			if (Earliest.HasValue)
			{
				DateTimeOffset value = valueOrDefault;
				timestamp = Earliest;
				if (!(value < timestamp))
				{
					goto IL_005d;
				}
			}
			Earliest = valueOrDefault;
			goto IL_005d;
		}
		goto IL_009f;
		IL_009f:
		bool num = (rec.Attributes & 0x10) != 0;
		if (num)
		{
			ulong? userdata = _steam.Userdata;
			if (userdata.HasValue)
			{
				ulong valueOrDefault2 = userdata.GetValueOrDefault();
				if (valueOrDefault2 != 0L && rec.ParentRef == valueOrDefault2 && (rec.Reason & 0x1200u) != 0 && rec.FileName.Length > 0 && rec.FileName.All(char.IsDigit))
				{
					_deletedAccountDirs.Add(rec);
				}
			}
		}
		if (num && string.Equals(rec.FileName, "config", StringComparison.OrdinalIgnoreCase))
		{
			_configDirs.Add(rec);
		}
		if (_filters.Count != 0)
		{
			string @object = rec.FileName.ToLowerInvariant();
			if (_filters.Any(@object.Contains))
			{
				_nameCandidates.Add(rec);
			}
		}
		return;
		IL_005d:
		if (Latest.HasValue)
		{
			DateTimeOffset value = valueOrDefault;
			timestamp = Latest;
			if (!(value > timestamp))
			{
				goto IL_009f;
			}
		}
		Latest = valueOrDefault;
		goto IL_009f;
	}

	public (List<UsnRecord> Hits, List<UsnRecord> DeletedAccountDirs, int DroppedOutsideSteam) Finish()
	{
		HashSet<ulong> known = new HashSet<ulong>(_steam.Dirs);
		HashSet<ulong> hashSet = (from d in _deletedAccountDirs
			select d.FileRef into r
			where r != 0
			select r).ToHashSet();
		foreach (ulong item in hashSet)
		{
			known.Add(item);
		}
		foreach (UsnRecord configDir in _configDirs)
		{
			if (configDir.FileRef != 0L && hashSet.Contains(configDir.ParentRef))
			{
				known.Add(configDir.FileRef);
			}
		}
		List<UsnRecord> list = (from h in _nameCandidates
			where known.Contains(h.ParentRef)
			orderby h.Usn
			select h).ToList();
		return (Hits: list, DeletedAccountDirs: _deletedAccountDirs.OrderBy((UsnRecord d) => d.Usn).ToList(), DroppedOutsideSteam: _nameCandidates.Count - list.Count);
	}
}
