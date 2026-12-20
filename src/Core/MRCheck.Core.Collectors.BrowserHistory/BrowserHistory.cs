using System;
using System.Collections.Generic;
using System.Linq;
using MRCheck.Contracts;

namespace MRCheck.Core.Collectors.BrowserHistory;

public static class BrowserHistory
{
	public static BrowserHistoryResult Build(IReadOnlyList<ReadBrowser> browsers, IReadOnlyCollection<string> domains, IReadOnlyCollection<string> denyDomains, IReadOnlyCollection<string> keywords, IReadOnlyCollection<string> denyTitlePhrases, KeywordMatchMode mode, int maxPerSource, int maxTotal)
	{
		List<BrowserFound> list = new List<BrowserFound>();
		Dictionary<string, BrowserHistoryEntry> dictionary = new Dictionary<string, BrowserHistoryEntry>(StringComparer.Ordinal);
		Dictionary<string, HashSet<string>> distinctByKey = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
		int num = 0;
		bool firefoxUnverified = false;
		foreach (ReadBrowser browser in browsers)
		{
			int count = browser.Rows.Count;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			DateTimeOffset? dateTimeOffset = null;
			DateTimeOffset? dateTimeOffset2 = null;
			foreach (BrowserRawRow row in browser.Rows)
			{
				string text = BrowserHistoryMatcher.HostOf(row.Url);
				DateTimeOffset? dateTimeOffset3 = ((browser.Engine == BrowserEngine.Firefox) ? BrowserHistoryTime.FromFirefox(row.LastVisitRaw) : BrowserHistoryTime.FromChromium(row.LastVisitRaw));
				DateTimeOffset valueOrDefault;
				if (dateTimeOffset3.HasValue)
				{
					valueOrDefault = dateTimeOffset3.GetValueOrDefault();
					if (dateTimeOffset.HasValue)
					{
						DateTimeOffset value = valueOrDefault;
						DateTimeOffset? dateTimeOffset4 = dateTimeOffset;
						if (!(value < dateTimeOffset4))
						{
							goto IL_0104;
						}
					}
					dateTimeOffset = valueOrDefault;
					goto IL_0104;
				}
				goto IL_013a;
				IL_0104:
				if (dateTimeOffset2.HasValue)
				{
					DateTimeOffset value = valueOrDefault;
					DateTimeOffset? dateTimeOffset4 = dateTimeOffset2;
					if (!(value > dateTimeOffset4))
					{
						goto IL_013a;
					}
				}
				dateTimeOffset2 = valueOrDefault;
				goto IL_013a;
				IL_013a:
				BrowserMatch? browserMatch = BrowserHistoryMatcher.Match(text, row.Title, domains, denyDomains, keywords, denyTitlePhrases, mode);
				if (browserMatch.HasValue)
				{
					BrowserMatch valueOrDefault2 = browserMatch.GetValueOrDefault();
					string text2 = UrlRedactor.Redact(row.Url);
					string source = (string.IsNullOrEmpty(browser.Profile) ? browser.Vendor : (browser.Vendor + " · " + browser.Profile));
					string text3 = $"{browser.Vendor} {browser.Profile} {(text2 ?? row.Url).ToLowerInvariant()}";
					hashSet.Add(text3);
					if (!distinctByKey.TryGetValue(text3, out HashSet<string> value2))
					{
						value2 = (distinctByKey[text3] = new HashSet<string>(StringComparer.OrdinalIgnoreCase));
					}
					value2.Add(row.Url);
					if (dictionary.TryGetValue(text3, out var value3))
					{
						dictionary[text3] = value3 with
						{
							VisitCount = value3.VisitCount + row.VisitCount,
							LastVisit = Later(value3.LastVisit, dateTimeOffset3),
							FirstVisit = Earlier(value3.FirstVisit, dateTimeOffset3)
						};
						continue;
					}
					dictionary[text3] = new BrowserHistoryEntry
					{
						Domain = (text ?? ""),
						Title = (row.Title ?? ""),
						Url = text2,
						LastVisit = dateTimeOffset3,
						FirstVisit = dateTimeOffset3,
						VisitCount = row.VisitCount,
						Source = source,
						MatchedByRule = valueOrDefault2.Rule,
						MatchedByTerm = valueOrDefault2.Term
					};
				}
			}
			num += count;
			bool flag = browser.Engine == BrowserEngine.Firefox && hashSet.Count > 0;
			if (flag)
			{
				firefoxUnverified = true;
			}
			list.Add(new BrowserFound
			{
				Vendor = browser.Vendor,
				Profile = browser.Profile,
				Kind = browser.Kind,
				Engine = ((browser.Engine == BrowserEngine.Firefox) ? "firefox" : "chromium"),
				Scanned = count,
				Matched = hashSet.Count,
				Earliest = dateTimeOffset,
				Latest = dateTimeOffset2,
				FreelistPercent = browser.FreelistPercent,
				Truncated = browser.Truncated,
				Unverified = flag
			});
		}
		List<BrowserHistoryEntry> list2 = dictionary.Select((KeyValuePair<string, BrowserHistoryEntry> kv) => kv.Value with
		{
			DistinctUrls = distinctByKey[kv.Key].Count
		}).ToList();
		int count2 = list2.Count;
		int perSource = ((maxPerSource > 0) ? maxPerSource : int.MaxValue);
		int count3 = ((maxTotal > 0) ? maxTotal : int.MaxValue);
		List<BrowserHistoryEntry> list3 = (from e in list2.GroupBy<BrowserHistoryEntry, string>((BrowserHistoryEntry e) => e.Source, StringComparer.Ordinal).SelectMany((IGrouping<string, BrowserHistoryEntry> g) => g.OrderByDescending((BrowserHistoryEntry e) => e.LastVisit ?? DateTimeOffset.MinValue).ThenBy<BrowserHistoryEntry, string>((BrowserHistoryEntry e) => e.Domain, StringComparer.Ordinal).Take(perSource))
			orderby e.LastVisit ?? DateTimeOffset.MinValue descending
			select e).ThenBy<BrowserHistoryEntry, string>((BrowserHistoryEntry e) => e.Domain, StringComparer.Ordinal).Take(count3).ToList();
		return new BrowserHistoryResult
		{
			Available = (browsers.Count > 0),
			Reason = ((browsers.Count > 0) ? null : "браузеров не найдено"),
			BrowsersFound = list.OrderByDescending((BrowserFound f) => f.Latest ?? DateTimeOffset.MinValue).ThenBy<BrowserFound, string>((BrowserFound f) => f.Vendor, StringComparer.Ordinal).ToList(),
			Entries = list3,
			EntriesScanned = num,
			EntriesMatched = count2,
			EntriesShown = list3.Count,
			EntriesCapped = (list3.Count < count2),
			FirefoxUnverified = firefoxUnverified
		};
	}

	private static DateTimeOffset? Later(DateTimeOffset? a, DateTimeOffset? b)
	{
		if (!a.HasValue)
		{
			return b;
		}
		if (!b.HasValue)
		{
			return a;
		}
		if (!(a > b))
		{
			return b;
		}
		return a;
	}

	private static DateTimeOffset? Earlier(DateTimeOffset? a, DateTimeOffset? b)
	{
		if (!a.HasValue)
		{
			return b;
		}
		if (!b.HasValue)
		{
			return a;
		}
		if (!(a < b))
		{
			return b;
		}
		return a;
	}
}
