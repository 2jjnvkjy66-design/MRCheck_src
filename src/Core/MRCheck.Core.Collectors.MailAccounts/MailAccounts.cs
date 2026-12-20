using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MRCheck.Contracts;

namespace MRCheck.Core.Collectors.MailAccounts;

public static class MailAccounts
{
	private static readonly Regex EmailRx = new Regex("^[A-Za-z0-9._%+\\-]+@[A-Za-z0-9.\\-]+\\.[A-Za-z]{2,}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly HashSet<string> MailRuDomains = new HashSet<string>(StringComparer.Ordinal) { "mail.ru", "bk.ru", "inbox.ru", "list.ru", "internet.ru" };

	public const int MaxIdentities = 20;

	public static bool IsEmail(string? s)
	{
		if (s != null)
		{
			int length = s.Length;
			if (length > 3 && length < 255)
			{
				return EmailRx.IsMatch(s);
			}
		}
		return false;
	}

	public static bool IsMailLoginHost(string? host)
	{
		if (string.IsNullOrEmpty(host))
		{
			return false;
		}
		string text = host.ToLowerInvariant();
		if (!(text == "accounts.google.com") && !(text == "mail.ru") && !text.EndsWith(".mail.ru", StringComparison.Ordinal))
		{
			return text.StartsWith("passport.yandex.", StringComparison.Ordinal);
		}
		return true;
	}

	public static string ProviderByDomain(string email)
	{
		string text = Domain(email);
		if ((text == "gmail.com" || text == "googlemail.com") ? true : false)
		{
			return "google";
		}
		if (MailRuDomains.Contains(text))
		{
			return "mailru";
		}
		if (text == "ya.ru" || text.StartsWith("yandex.", StringComparison.Ordinal))
		{
			return "yandex";
		}
		return "other";
	}

	public static string Classify(MailHit hit)
	{
		string source = hit.Source;
		if (!(source == "browser_account"))
		{
			if (source == "saved_login")
			{
				string text = (hit.LoginHost ?? "").ToLowerInvariant();
				if (text == "accounts.google.com")
				{
					return "google";
				}
				if (text == "mail.ru" || text.EndsWith(".mail.ru", StringComparison.Ordinal))
				{
					return "mailru";
				}
				if (text.StartsWith("passport.yandex.", StringComparison.Ordinal))
				{
					return "yandex";
				}
				return ProviderByDomain(hit.Email);
			}
			return ProviderByDomain(hit.Email);
		}
		if (hit.EdgeAccount)
		{
			return "microsoft";
		}
		if (!(ProviderByDomain(hit.Email) == "yandex"))
		{
			return "google";
		}
		return "yandex";
	}

	public static MailScanResult Build(IEnumerable<MailHit> hits, IReadOnlyList<string> browsers, int profilesScanned, int readErrors, IReadOnlyList<string> keywords)
	{
		List<MailHit> source = hits.Where((MailHit h) => IsEmail(h.Email)).ToList();
		List<IGrouping<(string, string), MailHit>> source2 = (from h in source.Where(delegate(MailHit h)
			{
				string source4 = h.Source;
				return (source4 == "browser_account" || source4 == "saved_login") ? true : false;
			})
			group h by (Email: h.Email.Trim().ToLowerInvariant(), Provider: Classify(h))).ToList();
		HashSet<string> confirmedEmails = source2.Select((IGrouping<(string Email, string Provider), MailHit> g) => g.Key.Email).ToHashSet<string>(StringComparer.Ordinal);
		HashSet<string> hashSet = (from h in source
			where h.Source == "autofill"
			select h.Email.Trim().ToLowerInvariant()).ToHashSet<string>(StringComparer.Ordinal);
		List<MailAccount> list = new List<MailAccount>();
		foreach (IGrouping<(string, string), MailHit> item in source2.OrderBy<IGrouping<(string, string), MailHit>, string>((IGrouping<(string Email, string Provider), MailHit> g) => g.Key.Email, StringComparer.Ordinal).ThenBy<IGrouping<(string, string), MailHit>, string>((IGrouping<(string Email, string Provider), MailHit> g) => g.Key.Provider, StringComparer.Ordinal))
		{
			List<MailHit> source3 = item.ToList();
			List<string> sources = source3.Select((MailHit h) => h.Source).Concat(hashSet.Contains(item.Key.Item1) ? ((IEnumerable<string>)new string[1] { "autofill" }) : ((IEnumerable<string>)Array.Empty<string>())).Distinct<string>(StringComparer.Ordinal)
				.OrderBy(SourceOrder)
				.ToList();
			List<MailLocation> locations = (from h in source3
				orderby SourceOrder(h.Source)
				select new MailLocation(h.Browser, h.Profile, h.ProfileDir, h.Source)).DistinctBy((MailLocation l) => (Browser: l.Browser, ProfileDir: l.ProfileDir)).ToList();
			list.Add(new MailAccount(item.Key.Item1, item.Key.Item2, sources, locations));
		}
		HashSet<string> second = (from h in source
			where h.Source == "browser_account" && Classify(h) == "google"
			select h.Email.ToLowerInvariant()).ToHashSet<string>(StringComparer.Ordinal);
		HashSet<string> first = (from h in source
			where h.Source == "saved_login" && Classify(h) == "google"
			select h.Email.ToLowerInvariant()).ToHashSet<string>(StringComparer.Ordinal);
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		string[] array = new string[3] { "browser_account", "saved_login", "autofill" };
		foreach (string s in array)
		{
			dictionary[s] = (from h in source
				where h.Source == s
				select h.Email.ToLowerInvariant()).Distinct<string>(StringComparer.Ordinal).Count();
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.Ordinal);
		array = new string[5] { "google", "mailru", "yandex", "microsoft", "other" };
		foreach (string p in array)
		{
			dictionary2[p] = list.Count((MailAccount a) => a.Provider == p);
		}
		List<MailAddressSeen> list2 = (from g in (from g in source.GroupBy<MailHit, string>((MailHit h) => h.Email.Trim().ToLowerInvariant(), StringComparer.Ordinal)
				orderby AllAddressesOrder(g.Key)
				select g).ThenBy<IGrouping<string, MailHit>, string>((IGrouping<string, MailHit> g) => g.Key, StringComparer.Ordinal)
			select new MailAddressSeen(g.Key, g.Select(BrowserLabel).Distinct<string>(StringComparer.Ordinal).ToList())).ToList();
		MailAccountsAggregate aggregate = new MailAccountsAggregate
		{
			Available = true,
			Browsers = browsers,
			ProfilesScanned = profilesScanned,
			AccountsShown = list.Count((MailAccount a) => MailSearchLinks.HasSearch(a.Provider)),
			ByProvider = dictionary2,
			BySource = dictionary,
			AddressesTotal = list2.Count,
			AutofillOnly = hashSet.Count((string k) => !confirmedEmails.Contains(k)),
			GoogleLoginNotInAccountInfo = first.Except(second).Any(),
			ReadErrors = readErrors
		};
		return new MailScanResult(list, keywords, aggregate)
		{
			AllAddresses = list2
		};
	}

	public static IReadOnlyList<MailIdentityHash> Identities(IEnumerable<MailAccount> accounts)
	{
		return (from a in accounts
			where MailSearchLinks.HasSearch(a.Provider)
			select MailIdentityNormalizer.Normalize(a.Email)).OfType<string>().Distinct<string>(StringComparer.Ordinal).OrderBy<string, string>((string n) => n, StringComparer.Ordinal)
			.Take(20)
			.Select(delegate(string n)
			{
				var (localMask, domain) = MailIdentityNormalizer.Mask(n);
				return new MailIdentityHash
				{
					LocalMask = localMask,
					Domain = domain,
					Sha256 = MailIdentityNormalizer.Sha256Hex(n)
				};
			})
			.ToList();
	}

	public static string BrowserLabel(MailHit h)
	{
		if (h.ProfileDir.Length != 0 && !(h.ProfileDir == "Default"))
		{
			return h.Browser + " / " + h.Profile;
		}
		return h.Browser;
	}

	private static int AllAddressesOrder(string email)
	{
		return ProviderByDomain(email) switch
		{
			"google" => 0, 
			"mailru" => 1, 
			"yandex" => 2, 
			_ => 3, 
		};
	}

	private static int SourceOrder(string source)
	{
		if (!(source == "browser_account"))
		{
			if (source == "saved_login")
			{
				return 1;
			}
			return 2;
		}
		return 0;
	}

	private static string Domain(string email)
	{
		int num = email.LastIndexOf('@');
		if (num >= 0)
		{
			int num2 = num + 1;
			return email.Substring(num2, email.Length - num2).Trim().ToLowerInvariant();
		}
		return "";
	}
}
