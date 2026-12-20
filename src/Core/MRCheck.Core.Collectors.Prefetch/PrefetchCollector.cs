using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using MRCheck.Core.Platform;

namespace MRCheck.Core.Collectors.Prefetch;

[SupportedOSPlatform("windows")]
public sealed class PrefetchCollector : IArtifactCollector
{
	public string TaskId => "prefetch";

	public object Collect(CollectionContext context)
	{
		string prefetchDir = context.PrefetchDir;
		if (!Directory.Exists(prefetchDir))
		{
			return new PrefetchResult
			{
				Path = prefetchDir,
				Accessible = false,
				Error = "каталог отсутствует"
			};
		}
		List<string> list;
		try
		{
			list = Directory.EnumerateFiles(prefetchDir).Select(Path.GetFileName).OfType<string>()
				.ToList();
		}
		catch (Exception ex)
		{
			return new PrefetchResult
			{
				Path = prefetchDir,
				Accessible = false,
				Error = "нет доступа: " + ex.Message + " (нужен запуск от администратора)"
			};
		}
		List<PrefetchEntry> list2 = new List<PrefetchEntry>();
		foreach (string item in list)
		{
			if (item.EndsWith(".pf", StringComparison.OrdinalIgnoreCase))
			{
				Timestamps timestamps = FileTimestamps.Of(Path.Combine(prefetchDir, item));
				int num = item.LastIndexOf('-');
				string exe = ((num >= 0) ? item.Substring(0, num) : item);
				list2.Add(new PrefetchEntry
				{
					Exe = exe,
					LastRun = timestamps.Modified,
					Created = timestamps.Created
				});
			}
		}
		return new PrefetchResult
		{
			Path = prefetchDir,
			Accessible = true,
			Entries = list2,
			Total = list2.Count,
			SteamSeen = list2.Any((PrefetchEntry e) => e.Exe.StartsWith("steam", StringComparison.OrdinalIgnoreCase)),
			RustSeen = list2.Any((PrefetchEntry e) => e.Exe.StartsWith("rust", StringComparison.OrdinalIgnoreCase))
		};
	}
}
