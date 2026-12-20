using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MRCheck.Core.Collectors.BrowserHistory;

public static class BrowserHistoryMatcher
{
	public static string? HostOf(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return null;
		}
		if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out Uri result))
		{
			return null;
		}
		bool flag;
		switch (result.Scheme)
		{
		case "http":
		case "https":
		case "ftp":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			return null;
		}
		string text = result.Host.ToLowerInvariant();
		if (text.StartsWith("www.", StringComparison.Ordinal))
		{
			string text2 = text;
			text = text2.Substring(4, text2.Length - 4);
		}
		if (text.Length != 0)
		{
			return text;
		}
		return null;
	}

	public static KeywordMatchMode ParseMode(string? mode)
	{
		string text = mode?.Trim().ToLowerInvariant();
		if (!(text == "host_only"))
		{
			if (text == "substring")
			{
				return KeywordMatchMode.Substring;
			}
			return KeywordMatchMode.HostAndTitle;
		}
		return KeywordMatchMode.HostOnly;
	}

	public static BrowserMatch? Match(string? host, string? title, IReadOnlyCollection<string> domains, IReadOnlyCollection<string> denyDomains, IReadOnlyCollection<string> keywords, IReadOnlyCollection<string> denyTitlePhrases, KeywordMatchMode mode)
	{
		if (host != null)
		{
			foreach (string denyDomain in denyDomains)
			{
				if (HostMatchesDomain(host, denyDomain))
				{
					return null;
				}
			}
			foreach (string domain in domains)
			{
				if (HostMatchesDomain(host, domain))
				{
					return new BrowserMatch("domain", NormalizeDomain(domain));
				}
			}
		}
		bool flag = !string.IsNullOrEmpty(title) && !TitleDenied(title, denyTitlePhrases);
		foreach (string keyword in keywords)
		{
			string text = keyword.Trim();
			if (text.Length != 0 && mode switch
			{
				KeywordMatchMode.HostOnly => host != null && WholeWord(host, text), 
				KeywordMatchMode.Substring => (host != null && host.Contains(text, StringComparison.OrdinalIgnoreCase)) || (flag && title.Contains(text, StringComparison.OrdinalIgnoreCase)), 
				_ => (host != null && WholeWord(host, text)) || (flag && WholeWord(title, text)), 
			})
			{
				return new BrowserMatch("keyword", text.ToLowerInvariant());
			}
		}
		return null;
	}

	private static bool TitleDenied(string title, IReadOnlyCollection<string> denyTitlePhrases)
	{
		foreach (string denyTitlePhrase in denyTitlePhrases)
		{
			string text = denyTitlePhrase.Trim();
			if (text.Length > 0 && title.Contains(text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HostMatchesDomain(string host, string domain)
	{
		string text = NormalizeDomain(domain);
		if (text.Length == 0)
		{
			return false;
		}
		if (!host.Equals(text, StringComparison.Ordinal))
		{
			return host.EndsWith("." + text, StringComparison.Ordinal);
		}
		return true;
	}

	private static string NormalizeDomain(string domain)
	{
		string text = domain.Trim().ToLowerInvariant();
		if (text.StartsWith("www.", StringComparison.Ordinal))
		{
			string text2 = text;
			text = text2.Substring(4, text2.Length - 4);
		}
		return text;
	}

	private static bool WholeWord(string text, string word)
	{
		string pattern = "(?<!\\w)" + Regex.Escape(word) + "(?!\\w)";
		return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}
}
