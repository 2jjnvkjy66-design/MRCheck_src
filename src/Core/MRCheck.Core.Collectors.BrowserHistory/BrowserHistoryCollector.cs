using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.BrowserHistory;

[SupportedOSPlatform("windows")]
public sealed class BrowserHistoryCollector : IArtifactCollector
{
	private const int DefaultMaxDepth = 4;

	private const int DefaultScanBudgetMs = 4000;

	private const int DefaultMaxRows = 50000;

	private const long DefaultMaxFileBytes = 536870912L;

	private const int DefaultMaxEntriesPerSource = 1000;

	private const int DefaultMaxEntriesTotal = 2000;

	private static readonly string[] DefaultScanRoots = new string[2] { "localappdata", "appdata" };

	private static readonly string[] DefaultDenyDomains = new string[3] { "rustcheatcheck.ru", "rchecker.com", "galium.gg" };

	public string TaskId => "browser_history";

	public object Collect(CollectionContext context)
	{
		IReadOnlyDictionary<string, object?>? taskParams = context.TaskParams;
		IReadOnlyList<string> allowMarkers = TaskParamsReader.GetStringList(taskParams, "allow_webviews") ?? Array.Empty<string>();
		IReadOnlyList<string> denyMarkers = TaskParamsReader.GetStringList(taskParams, "deny_webviews") ?? Array.Empty<string>();
		IReadOnlyList<string> scanRoots = TaskParamsReader.GetStringList(taskParams, "scan_roots") ?? DefaultScanRoots;
		int maxDepth = (int)TaskParamsReader.GetLong(taskParams, "max_depth").GetValueOrDefault(4L);
		int budgetMs = (int)TaskParamsReader.GetLong(taskParams, "scan_budget_ms").GetValueOrDefault(4000L);
		int maxRows = (int)TaskParamsReader.GetLong(taskParams, "max_rows").GetValueOrDefault(50000L);
		long valueOrDefault = TaskParamsReader.GetLong(taskParams, "max_file_bytes").GetValueOrDefault(536870912L);
		IReadOnlyList<string> domains = TaskParamsReader.GetStringList(taskParams, "domains") ?? Array.Empty<string>();
		IReadOnlyList<string> denyDomains = TaskParamsReader.GetStringList(taskParams, "deny_domains") ?? DefaultDenyDomains;
		IReadOnlyList<string> keywords = TaskParamsReader.GetStringList(taskParams, "keywords") ?? Array.Empty<string>();
		IReadOnlyList<string> denyTitlePhrases = TaskParamsReader.GetStringList(taskParams, "deny_title_phrases") ?? Array.Empty<string>();
		KeywordMatchMode mode = BrowserHistoryMatcher.ParseMode(TaskParamsReader.GetString(taskParams, "match_mode"));
		int maxPerSource = (int)TaskParamsReader.GetLong(taskParams, "max_entries_per_source").GetValueOrDefault(1000L);
		int maxTotal = (int)TaskParamsReader.GetLong(taskParams, "max_entries_total").GetValueOrDefault(2000L);
		try
		{
			DiscoveryResult discoveryResult = new BrowserDiscovery(BrowserCatalog.Default, allowMarkers, denyMarkers, maxDepth, budgetMs).Find(context.LocalAppDataDir, context.RoamingAppDataDir, context.SteamPath, scanRoots);
			if (discoveryResult.Databases.Count == 0)
			{
				return new BrowserHistoryResult
				{
					Available = false,
					Reason = "браузеров не найдено",
					ScanDirsVisited = discoveryResult.DirsVisited,
					ScanBudgetExhausted = discoveryResult.BudgetExhausted
				};
			}
			List<ReadBrowser> list = new List<ReadBrowser>();
			int num = 0;
			foreach (DiscoveredDb database in discoveryResult.Databases)
			{
				BrowserDbReadResult browserDbReadResult = BrowserHistoryReader.Read(database.DbPath, database.Engine, maxRows, valueOrDefault);
				if (!browserDbReadResult.Ok)
				{
					num++;
				}
				else
				{
					list.Add(new ReadBrowser(database.Vendor, database.Profile, database.Kind, database.Engine, browserDbReadResult.Rows, browserDbReadResult.FreelistPercent, browserDbReadResult.Truncated));
				}
			}
			if (list.Count == 0)
			{
				return new BrowserHistoryResult
				{
					Available = false,
					Reason = "базы истории недоступны",
					ScanDirsVisited = discoveryResult.DirsVisited,
					ScanBudgetExhausted = discoveryResult.BudgetExhausted
				};
			}
			return BrowserHistory.Build(list, domains, denyDomains, keywords, denyTitlePhrases, mode, maxPerSource, maxTotal)with
			{
				ScanDirsVisited = discoveryResult.DirsVisited,
				ScanBudgetExhausted = discoveryResult.BudgetExhausted
			};
		}
		catch (Exception ex)
		{
			return new BrowserHistoryResult
			{
				Available = false,
				Reason = "Не удалось прочитать историю браузеров",
				Error = ex.Message
			};
		}
	}
}
