using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using MRCheck.Core.Platform;
using MRCheck.Core.Steam;

namespace MRCheck.Core.Collectors.SteamFiles;

[SupportedOSPlatform("windows")]
public sealed class SteamFilesCollector : IArtifactCollector
{
	private const string RustAppId = "252490";

	public string TaskId => "steam_files";

	public object Collect(CollectionContext context)
	{
		string steamPath = context.SteamPath;
		Dictionary<string, SteamAccount> accounts = new Dictionary<string, SteamAccount>(StringComparer.Ordinal);
		if (string.IsNullOrEmpty(steamPath) || !Directory.Exists(steamPath))
		{
			return new SteamFilesResult
			{
				SteamPath = steamPath,
				Error = "Steam не найден"
			};
		}
		Timestamps timestamps = FileTimestamps.Of(steamPath);
		string path = Path.Combine(steamPath, "config", "loginusers.vdf");
		List<LoginUsersAccount> list = new List<LoginUsersAccount>();
		string key;
		LoginUsersArtifact loginusers;
		if (File.Exists(path))
		{
			Timestamps timestamps2 = FileTimestamps.Of(path);
			if (VdfParser.Dig(VdfParser.Parse(TextFiles.Read(path) ?? ""), "users") is Dictionary<string, object> dictionary)
			{
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					item.Deconstruct(out key, out var value);
					string text = key;
					if (value is Dictionary<string, object> dictionary2)
					{
						string text2 = dictionary2.GetValueOrDefault("AccountName") as string;
						string text3 = dictionary2.GetValueOrDefault("PersonaName") as string;
						bool flag = dictionary2.GetValueOrDefault("MostRecent") as string == "1";
						string text4 = dictionary2.GetValueOrDefault("Timestamp") as string;
						list.Add(new LoginUsersAccount
						{
							Steamid64 = text,
							AccountName = text2,
							PersonaName = text3,
							MostRecent = flag,
							Timestamp = text4
						});
						SteamAccount steamAccount = Acc(text);
						steamAccount.Sources.Add("loginusers.vdf");
						if (text2 != null)
						{
							steamAccount.AccountName = text2;
						}
						if (text3 != null)
						{
							steamAccount.PersonaName = text3;
						}
						steamAccount.MostRecent = flag;
						if (text4 != null)
						{
							steamAccount.Timestamp = text4;
						}
					}
				}
			}
			loginusers = new LoginUsersArtifact
			{
				Path = path,
				Exists = true,
				Created = timestamps2.Created,
				Modified = timestamps2.Modified,
				Accounts = list
			};
		}
		else
		{
			loginusers = new LoginUsersArtifact
			{
				Path = path,
				Exists = false
			};
		}
		string path2 = Path.Combine(steamPath, "config", "config.vdf");
		List<ConfigAccount> cfgAccounts = new List<ConfigAccount>();
		ConfigVdfArtifact configVdf;
		if (File.Exists(path2))
		{
			Timestamps timestamps3 = FileTimestamps.Of(path2);
			Walk(VdfParser.Parse(TextFiles.Read(path2) ?? ""));
			configVdf = new ConfigVdfArtifact
			{
				Path = path2,
				Exists = true,
				Created = timestamps3.Created,
				Modified = timestamps3.Modified,
				Accounts = cfgAccounts
			};
		}
		else
		{
			configVdf = new ConfigVdfArtifact
			{
				Path = path2,
				Exists = false
			};
		}
		List<SsfnFile> list2 = new List<SsfnFile>();
		try
		{
			foreach (string item2 in Directory.EnumerateFiles(steamPath))
			{
				string fileName = Path.GetFileName(item2);
				if (fileName.StartsWith("ssfn", StringComparison.OrdinalIgnoreCase))
				{
					Timestamps timestamps4 = FileTimestamps.Of(item2);
					list2.Add(new SsfnFile
					{
						Name = fileName,
						Created = timestamps4.Created,
						Modified = timestamps4.Modified
					});
				}
			}
		}
		catch (Exception)
		{
		}
		string path3 = Path.Combine(steamPath, "userdata");
		List<UserdataEntry> list3 = new List<UserdataEntry>();
		bool flag2 = Directory.Exists(path3);
		if (flag2)
		{
			try
			{
				foreach (string item3 in Directory.EnumerateDirectories(path3))
				{
					string fileName2 = Path.GetFileName(item3);
					if (fileName2.Length == 0 || fileName2 == "0" || !fileName2.All(char.IsDigit))
					{
						continue;
					}
					string text5 = SteamIds.AccountIdToSteamId64(fileName2);
					Timestamps timestamps5 = FileTimestamps.Of(item3);
					string text6 = null;
					string text7 = null;
					string rustLastPlayed = null;
					int installedAppCount = 0;
					string path4 = Path.Combine(item3, "config", "localconfig.vdf");
					bool flag3 = File.Exists(path4);
					if (flag3)
					{
						Dictionary<string, object> node2 = VdfParser.Parse(TextFiles.Read(path4) ?? "");
						text6 = VdfParser.Dig(node2, "UserLocalConfigStore", "friends", "PersonaName") as string;
						if (VdfParser.Dig(node2, "UserLocalConfigStore", "Software", "Valve", "Steam", "apps") is Dictionary<string, object> dictionary3)
						{
							installedAppCount = dictionary3.Count;
							if (dictionary3.GetValueOrDefault("252490") is Dictionary<string, object> dictionary4)
							{
								text7 = dictionary4.GetValueOrDefault("Playtime") as string;
								rustLastPlayed = dictionary4.GetValueOrDefault("LastPlayed") as string;
							}
						}
					}
					list3.Add(new UserdataEntry
					{
						Accountid = fileName2,
						Steamid64 = text5,
						Created = timestamps5.Created,
						Modified = timestamps5.Modified,
						PersonaName = text6,
						RustPlaytimeMinutes = text7,
						RustLastPlayed = rustLastPlayed,
						InstalledAppCount = installedAppCount,
						HasAccountStructure = flag3
					});
					if (!flag3 || string.IsNullOrEmpty(text5))
					{
						continue;
					}
					SteamAccount steamAccount2 = Acc(text5);
					steamAccount2.Sources.Add("userdata");
					if (text6 != null)
					{
						SteamAccount steamAccount3 = steamAccount2;
						if (steamAccount3.PersonaName == null)
						{
							key = (steamAccount3.PersonaName = text6);
						}
					}
					if (!string.IsNullOrEmpty(text7))
					{
						steamAccount2.RustPlaytimeMinutes = text7;
					}
				}
			}
			catch (Exception)
			{
			}
		}
		string path5 = Path.Combine(steamPath, "logs");
		List<LogFile> list4 = new List<LogFile>();
		bool flag4 = Directory.Exists(path5);
		if (flag4)
		{
			try
			{
				foreach (string item4 in Directory.EnumerateFiles(path5))
				{
					string fileName3 = Path.GetFileName(item4);
					Timestamps timestamps6 = FileTimestamps.Of(item4);
					list4.Add(new LogFile
					{
						Name = fileName3,
						Modified = timestamps6.Modified,
						Size = new FileInfo(item4).Length
					});
					if (!fileName3.Equals("connection_log.txt", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					foreach (string item5 in SteamIds.Extract(TextFiles.Read(item4, 3000000) ?? ""))
					{
						Acc(item5).Sources.Add("connection_log.txt");
					}
				}
			}
			catch (Exception)
			{
			}
		}
		LogsArtifact logs = new LogsArtifact
		{
			Path = path5,
			Exists = flag4,
			Files = list4
		};
		IReadOnlyList<SteamLiveIds.LocationSpec> readOnlyList = SteamLiveIds.SelectSpecs(TaskParamsReader.GetStringList(context.TaskParams, "live_id_locations"));
		List<SteamLiveIds.Hit> list5 = new List<SteamLiveIds.Hit>();
		foreach (SteamLiveIds.LocationSpec item6 in readOnlyList)
		{
			string path6 = Path.Combine(steamPath, item6.RelativeDir);
			if (!Directory.Exists(path6))
			{
				continue;
			}
			try
			{
				foreach (string item7 in (item6.Kind == SteamLiveIds.Location.ControllerConfigs) ? Directory.EnumerateDirectories(path6) : Directory.EnumerateFiles(path6))
				{
					(string, string)? tuple = SteamLiveIds.ParseName(item6.Kind, Path.GetFileName(item7));
					if (tuple.HasValue)
					{
						(string, string) valueOrDefault = tuple.GetValueOrDefault();
						Timestamps timestamps7 = FileTimestamps.Of(item7);
						list5.Add(new SteamLiveIds.Hit(valueOrDefault.Item1, item6.Kind, valueOrDefault.Item2, timestamps7.Modified));
					}
				}
			}
			catch (Exception)
			{
			}
		}
		foreach (KeyValuePair<string, SteamLiveIds.Aggregate> item8 in SteamLiveIds.BuildAggregates(list5))
		{
			item8.Deconstruct(out key, out var value2);
			string sid2 = key;
			SteamLiveIds.Aggregate aggregate = value2;
			SteamAccount steamAccount4 = Acc(sid2);
			foreach (string source in aggregate.Sources)
			{
				if (!steamAccount4.Sources.Contains(source))
				{
					steamAccount4.Sources.Add(source);
				}
			}
			foreach (string gameStatsAppid in aggregate.GameStatsAppids)
			{
				if (!steamAccount4.GameStatsAppids.Contains(gameStatsAppid))
				{
					steamAccount4.GameStatsAppids.Add(gameStatsAppid);
				}
			}
			if (aggregate.GameStatsChangedAt.HasValue)
			{
				steamAccount4.GameStatsChangedAt = aggregate.GameStatsChangedAt;
			}
		}
		Dictionary<string, bool> identityFilesPresent = new Dictionary<string, bool>
		{
			["loginusers.vdf"] = File.Exists(path),
			["config.vdf"] = File.Exists(path2),
			["ssfn"] = list2.Count > 0
		};
		return new SteamFilesResult
		{
			SteamPath = steamPath,
			SteamDirCreated = timestamps.Created,
			Accounts = accounts,
			SsfnCount = list2.Count,
			Artifacts = new SteamArtifacts
			{
				Loginusers = loginusers,
				ConfigVdf = configVdf,
				SsfnFiles = list2,
				Userdata = new UserdataArtifact
				{
					Path = path3,
					Exists = flag2,
					Entries = list3
				},
				Logs = logs
			},
			IdentityFilesPresent = identityFilesPresent
		};
		SteamAccount Acc(string sid)
		{
			if (!accounts.TryGetValue(sid, out SteamAccount value4))
			{
				value4 = new SteamAccount();
				accounts[sid] = value4;
			}
			return value4;
		}
		void Walk(Dictionary<string, object?> node)
		{
			foreach (KeyValuePair<string, object> item9 in node)
			{
				item9.Deconstruct(out var key2, out var value3);
				string text9 = key2;
				object obj = value3;
				if (text9 == "Accounts" && obj is Dictionary<string, object> dictionary5)
				{
					foreach (KeyValuePair<string, object> item10 in dictionary5)
					{
						item10.Deconstruct(out key2, out value3);
						string text10 = key2;
						string text11 = ((value3 is Dictionary<string, object> dictionary6) ? (dictionary6.GetValueOrDefault("SteamID") as string) : null);
						cfgAccounts.Add(new ConfigAccount
						{
							AccountName = text10,
							Steamid64 = text11
						});
						if (!string.IsNullOrEmpty(text11))
						{
							SteamAccount steamAccount5 = Acc(text11);
							steamAccount5.Sources.Add("config.vdf");
							SteamAccount steamAccount6 = steamAccount5;
							if (steamAccount6.AccountName == null)
							{
								key2 = (steamAccount6.AccountName = text10);
							}
						}
					}
				}
				if (obj is Dictionary<string, object> node3)
				{
					Walk(node3);
				}
			}
		}
	}
}
