using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using MRCheck.Core.Native;
using MRCheck.Core.Signing;

namespace MRCheck.Core.Collectors.Downloads;

[SupportedOSPlatform("windows")]
public sealed class DownloadsCollector : IArtifactCollector
{
	private const int MaxFiles = 5000;

	private const int MaxZoneBytes = 16384;

	private const int DefaultSignatureTimeoutMs = 10000;

	private const long DefaultMaxSignatureBytes = 134217728L;

	private const int DefaultSignatureBudgetMs = 12000;

	private static readonly string[] DefaultShownExtensions = new string[32]
	{
		"exe", "msi", "msix", "appx", "appxbundle", "msu", "bat", "cmd", "ps1", "vbs",
		"js", "wsf", "hta", "scr", "com", "cpl", "dll", "jar", "apk", "zip",
		"rar", "7z", "tar", "gz", "tgz", "bz2", "xz", "cab", "iso", "img",
		"vhd", "vhdx"
	};

	private static readonly string[] DefaultScanDirs = new string[2] { "downloads", "desktop" };

	public string TaskId => "downloads";

	public object Collect(CollectionContext context)
	{
		IReadOnlyList<string> readOnlyList = TaskParamsReader.GetStringList(context.TaskParams, "shown_extensions") ?? DefaultShownExtensions;
		IReadOnlyList<string> scanDirs = TaskParamsReader.GetStringList(context.TaskParams, "scan_dirs") ?? DefaultScanDirs;
		int timeoutMs = (int)TaskParamsReader.GetLong(context.TaskParams, "signature_timeout_ms").GetValueOrDefault(10000L);
		long valueOrDefault = TaskParamsReader.GetLong(context.TaskParams, "max_signature_bytes").GetValueOrDefault(134217728L);
		int budgetMs = (int)TaskParamsReader.GetLong(context.TaskParams, "signature_budget_ms").GetValueOrDefault(12000L);
		string downloadsDir = context.DownloadsDir;
		try
		{
			if (string.IsNullOrEmpty(downloadsDir) || !Directory.Exists(downloadsDir))
			{
				return new DownloadsResult
				{
					Available = false,
					Reason = "папка Загрузок не найдена",
					DownloadsPath = downloadsDir,
					ShownExtensions = readOnlyList,
					ScanDirs = scanDirs
				};
			}
			DateTimeOffset? folderLastModified = null;
			try
			{
				folderLastModified = new DirectoryInfo(downloadsDir).LastWriteTimeUtc;
			}
			catch (Exception)
			{
			}
			List<FileInfo> list;
			try
			{
				list = new DirectoryInfo(downloadsDir).EnumerateFiles().Take(5001).ToList();
			}
			catch (Exception ex2)
			{
				return new DownloadsResult
				{
					Available = false,
					Reason = "нет доступа к папке Загрузок",
					Error = ex2.Message,
					DownloadsPath = downloadsDir,
					FolderLastModified = folderLastModified,
					ShownExtensions = readOnlyList,
					ScanDirs = scanDirs
				};
			}
			bool flag = list.Count > 5000;
			if (flag)
			{
				list = list.Take(5000).ToList();
			}
			List<DownloadFile> list2 = new List<DownloadFile>();
			List<FileInfo> list3 = new List<FileInfo>();
			int num = 0;
			int num2 = 0;
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (FileInfo item in list)
			{
				if (!DownloadsClassifier.IsShown(item.Name, readOnlyList))
				{
					num2++;
					string key = DownloadsClassifier.Category(item.Name);
					dictionary[key] = dictionary.GetValueOrDefault(key) + 1;
					continue;
				}
				ZoneInfo zoneInfo = ZoneIdentifier.Parse(AlternateDataStreams.TryRead(item.FullName, "Zone.Identifier", 16384));
				if ((object)zoneInfo != null)
				{
					num++;
				}
				if (DownloadsClassifier.IsSignatureEligible(item.Name))
				{
					list3.Add(item);
				}
				list2.Add(new DownloadFile
				{
					Name = item.Name,
					ModifiedAt = SafeMtime(item),
					Size = SafeLength(item),
					Zone = zoneInfo,
					Signature = null
				});
			}
			Dictionary<string, SignatureInfo> sigByName = RunSignaturePass(list3, valueOrDefault, timeoutMs, budgetMs);
			if (sigByName.Count > 0)
			{
				list2 = list2.Select((DownloadFile r) => (!sigByName.TryGetValue(r.Name, out SignatureInfo value)) ? r : r with
				{
					Signature = value
				}).ToList();
			}
			list2 = list2.OrderByDescending((DownloadFile r) => r.ModifiedAt ?? DateTimeOffset.MinValue).ToList();
			List<ExternalZonedFile> externalZoned = CollectExternalZoned(context, scanDirs, readOnlyList);
			return new DownloadsResult
			{
				Available = true,
				DownloadsPath = downloadsDir,
				FolderLastModified = folderLastModified,
				Total = list2.Count + num2,
				HiddenCount = num2,
				HiddenCategories = dictionary,
				WithMotw = num,
				ShownExtensions = readOnlyList,
				ScanDirs = scanDirs,
				Truncated = flag,
				Files = list2,
				ExternalZoned = externalZoned
			};
		}
		catch (Exception ex3)
		{
			return new DownloadsResult
			{
				Available = false,
				Reason = "Не удалось прочитать папку Загрузок",
				Error = ex3.Message,
				DownloadsPath = downloadsDir,
				ShownExtensions = readOnlyList,
				ScanDirs = scanDirs
			};
		}
	}

	private static List<ExternalZonedFile> CollectExternalZoned(CollectionContext context, IReadOnlyList<string> scanDirs, IReadOnlyList<string> shown)
	{
		List<ExternalZonedFile> list = new List<ExternalZonedFile>();
		foreach (string scanDir in scanDirs)
		{
			if (scanDir.Equals("downloads", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string text = MapScanDir(context, scanDir);
			if (text == null || !Directory.Exists(text))
			{
				continue;
			}
			IEnumerable<FileInfo> enumerable;
			try
			{
				enumerable = new DirectoryInfo(text).EnumerateFiles().Take(5000);
			}
			catch (Exception)
			{
				continue;
			}
			foreach (FileInfo item in enumerable)
			{
				if (list.Count >= 1000)
				{
					return list;
				}
				if (DownloadsClassifier.IsShown(item.Name, shown))
				{
					ZoneInfo zoneInfo = ZoneIdentifier.Parse(AlternateDataStreams.TryRead(item.FullName, "Zone.Identifier", 16384));
					if ((object)zoneInfo != null)
					{
						list.Add(new ExternalZonedFile
						{
							Path = item.FullName,
							ModifiedAt = SafeMtime(item),
							Zone = zoneInfo
						});
					}
				}
			}
		}
		return list.OrderByDescending((ExternalZonedFile r) => r.ModifiedAt ?? DateTimeOffset.MinValue).ToList();
	}

	private static string? MapScanDir(CollectionContext context, string name)
	{
		return name.ToLowerInvariant() switch
		{
			"downloads" => context.DownloadsDir, 
			"desktop" => context.DesktopDir, 
			"documents" => context.DocumentsDir, 
			_ => null, 
		};
	}

	private static Dictionary<string, SignatureInfo> RunSignaturePass(List<FileInfo> eligible, long maxBytes, int timeoutMs, int budgetMs)
	{
		Dictionary<string, SignatureInfo> dictionary = new Dictionary<string, SignatureInfo>(StringComparer.OrdinalIgnoreCase);
		if (eligible.Count == 0)
		{
			return dictionary;
		}
		Func<string, SignatureInfo> func = SignatureVerifier.BudgetedVerifier(maxBytes, timeoutMs, budgetMs);
		foreach (FileInfo item in eligible.OrderBy(SafeLength).ThenBy<FileInfo, string>((FileInfo f) => f.Name, StringComparer.OrdinalIgnoreCase))
		{
			SignatureInfo signatureInfo = func(item.FullName);
			if ((object)signatureInfo != null)
			{
				dictionary[item.Name] = signatureInfo;
			}
		}
		return dictionary;
	}

	private static DateTimeOffset? SafeMtime(FileInfo f)
	{
		try
		{
			return f.LastWriteTimeUtc;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static long SafeLength(FileInfo f)
	{
		try
		{
			return f.Length;
		}
		catch (Exception)
		{
			return 0L;
		}
	}
}
