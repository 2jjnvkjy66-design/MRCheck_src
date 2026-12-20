using System;

namespace MRCheck.Contracts;

public static class UrlRedactor
{
	public const int MaxLength = 200;

	public static string? Redact(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return null;
		}
		if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out Uri result))
		{
			return null;
		}
		string text = result.Scheme.ToLowerInvariant();
		bool flag;
		switch (text)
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
		string host = result.Host;
		if (string.IsNullOrEmpty(host))
		{
			return null;
		}
		string absolutePath = result.AbsolutePath;
		string text2 = text + "://" + host + absolutePath;
		if (text2.Length > 200)
		{
			text2 = string.Concat(text2.AsSpan(0, 200), "…");
		}
		return text2;
	}
}
