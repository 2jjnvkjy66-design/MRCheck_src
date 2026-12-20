using System;
using System.Collections.Generic;
using System.Linq;

namespace MRCheck.Core.Collectors.MailAccounts;

public static class MailSearchLinks
{
	public const string EmailPlaceholder = "{email}";

	public static string GoogleQuery(IReadOnlyList<string> keywords)
	{
		List<string> list = Clean(keywords);
		if (list.Count == 0)
		{
			return "";
		}
		return "in:anywhere (" + string.Join(" OR ", list.Select(Quote)) + ")";
	}

	public static string ServiceQuery(IReadOnlyList<string> keywords)
	{
		return string.Join(" OR ", Clean(keywords).Select(Quote));
	}

	public static string GoogleByAddress(string email, IReadOnlyList<string> keywords)
	{
		return "https://mail.google.com/mail/?authuser=" + Uri.EscapeDataString(email.Trim()) + Fragment("#search/", GoogleQuery(keywords));
	}

	public static string MailRu(IReadOnlyList<string> keywords)
	{
		string text = ServiceQuery(keywords);
		if (text == null || text.Length <= 0)
		{
			return "https://e.mail.ru/inbox/";
		}
		return "https://e.mail.ru/search/?q_query=" + Uri.EscapeDataString(text);
	}

	public static string Yandex(IReadOnlyList<string> keywords)
	{
		return "https://mail.yandex.ru/" + Fragment("#/search?request=", ServiceQuery(keywords));
	}

	public static string Lookup(string template, string? email)
	{
		return template.Replace("{email}", (email == null) ? "" : Uri.EscapeDataString(email.Trim()), StringComparison.Ordinal);
	}

	public static bool HasSearch(string provider)
	{
		switch (provider)
		{
		case "google":
		case "mailru":
		case "yandex":
			return true;
		default:
			return false;
		}
	}

	public static string? ForAccount(MailAccount account, IReadOnlyList<string> keywords)
	{
		return account.Provider switch
		{
			"google" => GoogleByAddress(account.Email, keywords), 
			"mailru" => MailRu(keywords), 
			"yandex" => Yandex(keywords), 
			_ => null, 
		};
	}

	private static string Fragment(string prefix, string query)
	{
		if (query.Length != 0)
		{
			return prefix + Uri.EscapeDataString(query);
		}
		return "";
	}

	private static string Quote(string k)
	{
		if (!k.Contains(' '))
		{
			return k;
		}
		return "\"" + k.Replace("\"", "") + "\"";
	}

	private static List<string> Clean(IReadOnlyList<string> keywords)
	{
		return (from k in keywords
			select k.Trim() into k
			where k.Length > 0
			select k).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
	}
}
