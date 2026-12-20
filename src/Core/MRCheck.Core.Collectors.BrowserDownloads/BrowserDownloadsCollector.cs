using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using MRCheck.Core.Collectors.BrowserHistory;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.BrowserDownloads;

[SupportedOSPlatform("windows")]
public sealed class BrowserDownloadsCollector : IArtifactCollector
{
	private const int DefaultMaxDepth = 4;

	private const int DefaultScanBudgetMs = 4000;

	private const int DefaultMaxRows = 20000;

	private const long DefaultMaxFileBytes = 536870912L;

	private const int DefaultMaxEntries = 500;

	private static readonly string[] DefaultScanRoots = new string[2] { "localappdata", "appdata" };

	private static readonly string[] DefaultShownExtensions = new string[28]
	{
		"exe", "msi", "msix", "appx", "appxbundle", "msu", "bat", "cmd", "ps1", "vbs",
		"js", "wsf", "hta", "scr", "com", "cpl", "dll", "jar", "apk", "zip",
		"rar", "7z", "tar", "gz", "tgz", "bz2", "xz", "iso"
	};

	public string TaskId => "browser_downloads";

	public object Collect(CollectionContext context)
	{
		IReadOnlyDictionary<string, object?>? taskParams = context.TaskParams;
		IReadOnlyList<string> shownExtensions = TaskParamsReader.GetStringList(taskParams, "shown_extensions") ?? DefaultShownExtensions;
		int maxEntries = (int)TaskParamsReader.GetLong(taskParams, "max_entries").GetValueOrDefault(500L);
		IReadOnlyList<string> scanRoots = TaskParamsReader.GetStringList(taskParams, "scan_roots") ?? DefaultScanRoots;
		int maxDepth = (int)TaskParamsReader.GetLong(taskParams, "max_depth").GetValueOrDefault(4L);
		int budgetMs = (int)TaskParamsReader.GetLong(taskParams, "scan_budget_ms").GetValueOrDefault(4000L);
		int maxRows = (int)TaskParamsReader.GetLong(taskParams, "max_rows").GetValueOrDefault(20000L);
		long valueOrDefault = TaskParamsReader.GetLong(taskParams, "max_file_bytes").GetValueOrDefault(536870912L);
		IReadOnlyList<string> allowMarkers = TaskParamsReader.GetStringList(taskParams, "allow_webviews") ?? Array.Empty<string>();
		IReadOnlyList<string> denyMarkers = TaskParamsReader.GetStringList(taskParams, "deny_webviews") ?? Array.Empty<string>();
		try
		{
			DiscoveryResult discoveryResult = new BrowserDiscovery(BrowserCatalog.Default, allowMarkers, denyMarkers, maxDepth, budgetMs).Find(context.LocalAppDataDir, context.RoamingAppDataDir, context.SteamPath, scanRoots);
			if (discoveryResult.Databases.Count == 0)
			{
				return new BrowserDownloadsResult
				{
					Available = false,
					Reason = "браузеров не найдено",
					ScanDirsVisited = discoveryResult.DirsVisited,
					ScanBudgetExhausted = discoveryResult.BudgetExhausted
				};
			}
			List<ReadDownloadsDb> list = new List<ReadDownloadsDb>();
			foreach (DiscoveredDb database in discoveryResult.Databases)
			{
				BrowserDownloadsReadResult browserDownloadsReadResult = BrowserDownloadsReader.Read(database.DbPath, database.Engine, maxRows, valueOrDefault);
				if (browserDownloadsReadResult.Ok)
				{
					list.Add(new ReadDownloadsDb(database.Vendor, database.Profile, database.Engine, browserDownloadsReadResult.Rows));
				}
			}
			if (list.Count == 0)
			{
				return new BrowserDownloadsResult
				{
					Available = false,
					Reason = "базы загрузок недоступны",
					ScanDirsVisited = discoveryResult.DirsVisited,
					ScanBudgetExhausted = discoveryResult.BudgetExhausted
				};
			}
			return BrowserDownloads.Build(list, shownExtensions, maxEntries)with
			{
				ScanDirsVisited = discoveryResult.DirsVisited,
				ScanBudgetExhausted = discoveryResult.BudgetExhausted
			};
		}
		catch (Exception ex)
		{
			return new BrowserDownloadsResult
			{
				Available = false,
				Reason = "Не удалось прочитать загрузки браузера",
				Error = ex.Message
			};
		}
	}
}
