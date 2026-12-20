using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Text.Json;
using MRCheck.Core.Collectors.BrowserHistory;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.MailAccounts;

[SupportedOSPlatform("windows")]
public sealed class MailAccountsCollector : IArtifactCollector
{
	public const string Id = "mail_accounts";

	public static readonly IReadOnlyList<string> Vendors = new string[6] { "Chrome", "Edge", "Yandex", "Brave", "Opera", "Opera GX" };

	private const int MaxRows = 20000;

	public string TaskId => "mail_accounts";

	public object Collect(CollectionContext context)
	{
		IReadOnlyList<string> keywords = TaskParamsReader.GetStringList(context.TaskParams, "mail_search_keywords") ?? Array.Empty<string>();
		try
		{
			List<MailHit> hits = new List<MailHit>();
			List<string> list = new List<string>();
			int num = 0;
			int errors = 0;
			foreach (BrowserSpec item in BrowserCatalog.Default.Where((BrowserSpec s) => Vendors.Contains(s.Vendor)))
			{
				string text = item.Base switch
				{
					BrowserBase.LocalAppData => Path.Combine(context.LocalAppDataDir, item.RelativeDir), 
					BrowserBase.Roaming => Path.Combine(context.RoamingAppDataDir, item.RelativeDir), 
					_ => null, 
				};
				if (text == null || !SafeDirExists(text))
				{
					continue;
				}
				string[] array = ((item.Layout != ProfileLayout.SingleDir) ? ChromiumProfiles(text) : ((!SafeFileExists(Path.Combine(text, "Preferences"))) ? Array.Empty<string>() : new string[1] { text }));
				if (array.Length != 0)
				{
					list.Add(item.Vendor);
					string[] array2 = array;
					foreach (string text2 in array2)
					{
						num++;
						string text3 = ((item.Layout == ProfileLayout.SingleDir) ? "" : Path.GetFileName(text2));
						string profile = ((item.Layout == ProfileLayout.SingleDir) ? item.Vendor : text3);
						ReadProfile(item.Vendor, profile, text3, text2, hits, ref errors);
					}
				}
			}
			MailScanResult mailScanResult = MailAccounts.Build(hits, list, num, errors, keywords)with
			{
				LookupUrl = LookupUrl(context),
				DoneDelaySeconds = DoneDelay(context)
			};
			context.MailSink?.Publish(mailScanResult);
			return TaskParamsReader.GetBool(context.TaskParams, "mail_link_identities") ? mailScanResult.Aggregate with
			{
				Identities = MailAccounts.Identities(mailScanResult.Accounts)
			} : mailScanResult.Aggregate;
		}
		catch (Exception ex)
		{
			MailAccountsAggregate mailAccountsAggregate = new MailAccountsAggregate
			{
				Available = false,
				Reason = "ошибка обхода браузеров: " + ex.GetType().Name
			};
			context.MailSink?.Publish(new MailScanResult(Array.Empty<MailAccount>(), keywords, mailAccountsAggregate));
			return mailAccountsAggregate;
		}
	}

	private static string? LookupUrl(CollectionContext context)
	{
		string text = TaskParamsReader.GetStringList(context.TaskParams, "mail_lookup_url")?.FirstOrDefault()?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!Uri.TryCreate(text.Replace("{email}", "x"), UriKind.Absolute, out Uri result) || (!(result.Scheme == Uri.UriSchemeHttps) && !(result.Scheme == Uri.UriSchemeHttp)))
		{
			return null;
		}
		return text;
	}

	internal static int? DoneDelay(CollectionContext context)
	{
		long? @long = TaskParamsReader.GetLong(context.TaskParams, "mail_done_delay_seconds");
		if (@long.HasValue)
		{
			long valueOrDefault = @long.GetValueOrDefault();
			return (int)Math.Clamp(valueOrDefault, 0L, 600L);
		}
		return null;
	}

	private static string[] ChromiumProfiles(string userData)
	{
		try
		{
			return (from d in Directory.EnumerateDirectories(userData).Where(delegate(string d)
				{
					string fileName = Path.GetFileName(d);
					return fileName == "Default" || fileName.StartsWith("Profile ", StringComparison.Ordinal);
				})
				where SafeFileExists(Path.Combine(d, "Preferences"))
				select d).OrderBy<string, string>((string d) => d, StringComparer.OrdinalIgnoreCase).ToArray();
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	private static void ReadProfile(string browser, string profile, string profileDir, string dir, List<MailHit> hits, ref int errors)
	{
		try
		{
			using FileStream utf8Json = new FileStream(Path.Combine(dir, "Preferences"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			using JsonDocument jsonDocument = JsonDocument.Parse(utf8Json);
			if (jsonDocument.RootElement.TryGetProperty("account_info", out var value) && value.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item in value.EnumerateArray())
				{
					if (item.ValueKind == JsonValueKind.Object && item.TryGetProperty("email", out var value2) && value2.ValueKind == JsonValueKind.String)
					{
						bool flag = item.EnumerateObject().Any((JsonProperty p) => p.Name.StartsWith("edge_account_", StringComparison.Ordinal));
						hits.Add(new MailHit(browser, profile, profileDir, "browser_account", value2.GetString() ?? "", null, flag || browser == "Edge"));
					}
				}
			}
		}
		catch
		{
			errors++;
		}
		string[] array = new string[2] { "Login Data", "Login Data For Account" };
		foreach (string path in array)
		{
			string text = Path.Combine(dir, path);
			if (!SafeFileExists(text))
			{
				continue;
			}
			IReadOnlyList<string[]> readOnlyList = MailDbReader.Query(text, "SELECT origin_url, username_value FROM logins", 2, 20000);
			if (readOnlyList == null)
			{
				errors++;
				continue;
			}
			foreach (string[] item2 in readOnlyList)
			{
				Uri result;
				string text2 = (Uri.TryCreate(item2[0] ?? "", UriKind.Absolute, out result) ? result.Host : "");
				if (MailAccounts.IsMailLoginHost(text2))
				{
					string text3 = (item2[1] ?? "").Trim();
					if (MailAccounts.IsEmail(text3))
					{
						hits.Add(new MailHit(browser, profile, profileDir, "saved_login", text3, text2.ToLowerInvariant()));
					}
				}
			}
		}
		string text4 = Path.Combine(dir, "Web Data");
		if (!SafeFileExists(text4))
		{
			return;
		}
		IReadOnlyList<string[]> readOnlyList2 = MailDbReader.Query(text4, "SELECT value FROM autofill WHERE value LIKE '%@%'", 1, 20000);
		if (readOnlyList2 == null)
		{
			errors++;
			return;
		}
		foreach (string[] item3 in readOnlyList2)
		{
			string text5 = (item3[0] ?? "").Trim();
			if (MailAccounts.IsEmail(text5))
			{
				hits.Add(new MailHit(browser, profile, profileDir, "autofill", text5));
			}
		}
	}

	private static bool SafeDirExists(string p)
	{
		try
		{
			return Directory.Exists(p);
		}
		catch
		{
			return false;
		}
	}

	private static bool SafeFileExists(string p)
	{
		try
		{
			return File.Exists(p);
		}
		catch
		{
			return false;
		}
	}
}
