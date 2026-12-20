using System;
using System.Collections.Generic;
using System.Linq;
using MRCheck.Contracts;
using MRCheck.Core.Collectors.BrowserHistory;
using MRCheck.Core.Collectors.Downloads;

namespace MRCheck.Core.Collectors.BrowserDownloads;

public static class BrowserDownloads
{
	public static BrowserDownloadsResult Build(IReadOnlyList<ReadDownloadsDb> dbs, IReadOnlyCollection<string> shownExtensions, int maxEntries)
	{
		List<BrowserDownloadEntry> list = new List<BrowserDownloadEntry>();
		int num = 0;
		foreach (ReadDownloadsDb db in dbs)
		{
			foreach (BrowserDownloadRawRow row in db.Rows)
			{
				num++;
				string text = BaseName(row.TargetPath);
				if (!string.IsNullOrEmpty(text) && DownloadsClassifier.IsShown(text, shownExtensions))
				{
					DateTimeOffset? downloadedAt = ((db.Engine == BrowserEngine.Firefox) ? BrowserHistoryTime.FromFirefox(row.StartTime) : BrowserHistoryTime.FromChromium(row.StartTime));
					list.Add(new BrowserDownloadEntry
					{
						FileName = text,
						Extension = DownloadsClassifier.NormalizeExtension(text),
						Host = HostOf(row.FinalUrl),
						Url = UrlRedactor.Redact(row.FinalUrl),
						TabHost = HostOf(row.TabUrl),
						DownloadedAt = downloadedAt,
						Bytes = row.ReceivedBytes,
						State = MapState(row.State, db.Engine),
						PresentOnDisk = row.PresentOnDisk,
						Mime = (string.IsNullOrWhiteSpace(row.Mime) ? null : row.Mime),
						Browser = db.Browser,
						Profile = db.Profile
					});
				}
			}
		}
		list.Sort((BrowserDownloadEntry a, BrowserDownloadEntry b) => Nullable.Compare(b.DownloadedAt, a.DownloadedAt));
		int count = list.Count;
		int deletedFromDisk = list.Count((BrowserDownloadEntry e) => !e.PresentOnDisk);
		bool truncated = false;
		if (maxEntries > 0 && list.Count > maxEntries)
		{
			list = list.Take(maxEntries).ToList();
			truncated = true;
		}
		return new BrowserDownloadsResult
		{
			Available = true,
			TotalSeen = num,
			Shown = count,
			DeletedFromDisk = deletedFromDisk,
			Truncated = truncated,
			SourceCount = dbs.Count,
			Entries = list
		};
	}

	private static string MapState(int s, BrowserEngine engine)
	{
		if (engine == BrowserEngine.Firefox)
		{
			return (s == 1) ? "complete" : "unknown";
		}
		return s switch
		{
			0 => "in_progress", 
			1 => "complete", 
			2 => "canceled", 
			4 => "interrupted", 
			_ => "unknown", 
		};
	}

	private static string? HostOf(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return null;
		}
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result))
		{
			return null;
		}
		return result.Host;
	}

	private static string BaseName(string? path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return "";
		}
		string text = path.Replace('/', '\\').TrimEnd('\\');
		int num = text.LastIndexOf('\\');
		if (num < 0 || num >= text.Length - 1)
		{
			return text;
		}
		string text2 = text;
		int num2 = num + 1;
		return text2.Substring(num2, text2.Length - num2);
	}
}
