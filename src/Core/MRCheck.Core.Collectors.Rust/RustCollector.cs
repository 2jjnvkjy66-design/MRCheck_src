using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Text.RegularExpressions;
using MRCheck.Core.Platform;
using MRCheck.Core.Steam;
using Microsoft.Win32;

namespace MRCheck.Core.Collectors.Rust;

[SupportedOSPlatform("windows")]
public sealed partial class RustCollector : IArtifactCollector
{
	private const string RustAppId = "252490";

	public string TaskId => "rust";

	public object Collect(CollectionContext context)
	{
		try
		{
			string steamPath = context.SteamPath;
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(steamPath))
			{
				string path = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
				if (File.Exists(path) && VdfParser.Dig(VdfParser.Parse(TextFiles.Read(path) ?? ""), "libraryfolders") is Dictionary<string, object> dictionary)
				{
					foreach (object value in dictionary.Values)
					{
						if (!(value is Dictionary<string, object> dictionary2))
						{
							if (value is string item)
							{
								list.Add(item);
							}
						}
						else if (dictionary2.GetValueOrDefault("path") is string item2)
						{
							list.Add(item2);
						}
					}
				}
				list.Add(steamPath);
			}
			List<string> list2 = list.Where((string p) => !string.IsNullOrEmpty(p)).Select(Path.GetFullPath).Distinct<string>(StringComparer.Ordinal)
				.OrderBy<string, string>((string p) => p, StringComparer.Ordinal)
				.ToList();
			List<AppOwner> list3 = new List<AppOwner>();
			RustAppmanifest rustAppmanifest = null;
			RustInstall install = null;
			foreach (string item3 in list2)
			{
				string path2 = Path.Combine(item3, "steamapps");
				if (!Directory.Exists(path2))
				{
					continue;
				}
				IEnumerable<string> enumerable;
				try
				{
					enumerable = Directory.EnumerateFiles(path2, "appmanifest_*.acf");
				}
				catch (Exception)
				{
					continue;
				}
				foreach (string item4 in enumerable)
				{
					Dictionary<string, object> dictionary3 = (VdfParser.Dig(VdfParser.Parse(TextFiles.Read(item4) ?? ""), "AppState") as Dictionary<string, object>) ?? new Dictionary<string, object>();
					string text = (dictionary3.GetValueOrDefault("appid") as string) ?? AppidFromFileName(item4);
					string text2 = dictionary3.GetValueOrDefault("LastOwner") as string;
					list3.Add(new AppOwner
					{
						Appid = (text ?? ""),
						Name = (dictionary3.GetValueOrDefault("name") as string),
						LastOwnerSteamid64 = text2
					});
					if (text != "252490" || (object)rustAppmanifest != null)
					{
						continue;
					}
					Timestamps timestamps = FileTimestamps.Of(item4);
					string text3 = dictionary3.GetValueOrDefault("installdir") as string;
					rustAppmanifest = new RustAppmanifest
					{
						Path = item4,
						LastOwner = text2,
						LastOwnerSteamid64 = text2,
						LastUpdated = (dictionary3.GetValueOrDefault("LastUpdated") as string),
						InstallDir = text3,
						SizeOnDisk = (dictionary3.GetValueOrDefault("SizeOnDisk") as string),
						FileCreated = timestamps.Created,
						FileModified = timestamps.Modified
					};
					string text4 = Path.Combine(item3, "steamapps", "common", string.IsNullOrEmpty(text3) ? "Rust" : text3);
					if (!Directory.Exists(text4))
					{
						continue;
					}
					Timestamps timestamps2 = FileTimestamps.Of(text4);
					string path3 = Path.Combine(text4, "cfg");
					bool flag = Directory.Exists(path3);
					List<RustCfgFile> list4 = new List<RustCfgFile>();
					if (flag)
					{
						try
						{
							foreach (string item5 in Directory.EnumerateFileSystemEntries(path3))
							{
								Timestamps timestamps3 = FileTimestamps.Of(item5);
								list4.Add(new RustCfgFile
								{
									Name = Path.GetFileName(item5),
									Modified = timestamps3.Modified,
									Created = timestamps3.Created
								});
							}
						}
						catch (Exception)
						{
						}
					}
					install = new RustInstall
					{
						Path = text4,
						Created = timestamps2.Created,
						Modified = timestamps2.Modified,
						CfgFiles = list4,
						CfgDirExists = flag
					};
				}
			}
			string text5 = null;
			string[] array = new string[3] { "Facepunch Studios LTD", "Facepunch", "Facepunch Studios" };
			foreach (string text6 in array)
			{
				string text7 = Path.Combine(context.HomeDir, "AppData", "LocalLow", text6, "Rust");
				if (Directory.Exists(text7))
				{
					text5 = text7;
					break;
				}
			}
			List<RustPlayerLog> list5 = new List<RustPlayerLog>();
			if (text5 != null)
			{
				try
				{
					foreach (string item6 in Directory.EnumerateFiles(text5))
					{
						if (item6.EndsWith(".log", StringComparison.OrdinalIgnoreCase))
						{
							Timestamps timestamps4 = FileTimestamps.Of(item6);
							string raw = TextFiles.Read(item6, 2000000) ?? "";
							list5.Add(new RustPlayerLog
							{
								Name = Path.GetFileName(item6),
								Created = timestamps4.Created,
								Modified = timestamps4.Modified,
								Servers = ExtractServers(raw)
							});
						}
					}
				}
				catch (Exception)
				{
				}
			}
			IReadOnlyDictionary<string, object> readOnlyDictionary = RegistryReader.ReadValues(RegistryHive.CurrentUser, "Software\\Facepunch Studios LTD\\Rust");
			return new RustResult
			{
				LibraryPaths = list2,
				Appmanifest = rustAppmanifest,
				Install = install,
				AppOwners = list3,
				PlayerLog = list5,
				LocallowPath = text5,
				LocallowExists = (text5 != null),
				PlayerprefsValueCount = readOnlyDictionary.Count
			};
		}
		catch (Exception ex4)
		{
			return new RustResult
			{
				Error = ex4.Message
			};
		}
	}

	private static IReadOnlyList<string> ExtractServers(string raw)
	{
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.Ordinal);
		foreach (Match item in ServerRegex().Matches(raw))
		{
			sortedSet.Add(item.Value);
		}
		return sortedSet.Take(50).ToList();
	}

	private static string? AppidFromFileName(string path)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		int num = fileNameWithoutExtension.LastIndexOf('_');
		if (num < 0 || num >= fileNameWithoutExtension.Length - 1)
		{
			return null;
		}
		string text = fileNameWithoutExtension;
		int num2 = num + 1;
		return text.Substring(num2, text.Length - num2);
	}

	[GeneratedRegex("\\b(?:\\d{1,3}\\.){3}\\d{1,3}:\\d{4,5}\\b")]
	private static partial Regex ServerRegex();
}
