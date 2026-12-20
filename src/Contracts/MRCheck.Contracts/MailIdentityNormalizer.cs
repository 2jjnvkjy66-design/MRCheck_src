using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace MRCheck.Contracts;

public static class MailIdentityNormalizer
{
	public const int Version = 1;

	public const string MaskStars = "******";

	private static readonly HashSet<string> YandexDomains = new HashSet<string>(StringComparer.Ordinal) { "yandex.ru", "ya.ru", "yandex.com", "yandex.by", "yandex.kz", "yandex.ua", "yandex.com.tr" };

	public static string? Normalize(string? email)
	{
		if (string.IsNullOrWhiteSpace(email))
		{
			return null;
		}
		string text = email.Trim().ToLowerInvariant();
		int num = text.LastIndexOf('@');
		if (num <= 0 || num == text.Length - 1)
		{
			return null;
		}
		string text2 = text.Substring(0, num);
		string text3 = text;
		int num2 = num + 1;
		string text4 = text3.Substring(num2, text3.Length - num2);
		if (text4.Contains('@') || !text4.Contains('.'))
		{
			return null;
		}
		if (text4 == "googlemail.com")
		{
			text4 = "gmail.com";
		}
		if (YandexDomains.Contains(text4))
		{
			text4 = "yandex.ru";
		}
		if ((text4 == "gmail.com" || text4 == "yandex.ru") ? true : false)
		{
			int num3 = text2.IndexOf('+');
			if (num3 >= 0)
			{
				text2 = text2.Substring(0, num3);
			}
		}
		if (text4 == "gmail.com")
		{
			text2 = text2.Replace(".", "");
		}
		if (text4 == "yandex.ru")
		{
			text2 = text2.Replace('.', '-');
		}
		if (text2.Length != 0)
		{
			return text2 + "@" + text4;
		}
		return null;
	}

	public static (string LocalMask, string Domain) Mask(string normalized)
	{
		int num = normalized.LastIndexOf('@');
		string text = normalized.Substring(0, num);
		int num2 = num + 1;
		string item = normalized.Substring(num2, normalized.Length - num2);
		object obj;
		if (text.Length < 3)
		{
			obj = "";
		}
		else
		{
			obj = text[text.Length - 1].ToString();
		}
		string text2 = (string)obj;
		char reference = text[0];
		return (LocalMask: string.Concat(new ReadOnlySpan<char>(ref reference), "******", text2), Domain: item);
	}

	public static string Sha256Hex(string normalized)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized))).ToLowerInvariant();
	}
}
