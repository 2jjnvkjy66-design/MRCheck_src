using System;
using System.Text;
using MRCheck.Contracts;

namespace MRCheck.Core.Collectors.Downloads;

public static class ZoneIdentifier
{
	public static ZoneInfo? Parse(byte[]? content)
	{
		if (content == null || content.Length == 0)
		{
			return null;
		}
		return ParseText(DecodeText(content));
	}

	public static ZoneInfo? ParseText(string text)
	{
		int? zoneId = null;
		string text2 = null;
		string text3 = null;
		bool flag = false;
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text4 = array[i].Trim().Trim('\ufeff');
			if (text4.Length == 0)
			{
				continue;
			}
			if (text4.StartsWith('[') && text4.EndsWith(']'))
			{
				if (text4.Equals("[ZoneTransfer]", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
				continue;
			}
			int num = text4.IndexOf('=');
			if (num <= 0)
			{
				continue;
			}
			string text5 = text4.Substring(0, num).Trim();
			string text6 = text4;
			int num2 = num + 1;
			string text7 = text6.Substring(num2, text6.Length - num2).Trim();
			if (text5.Equals("ZoneId", StringComparison.OrdinalIgnoreCase))
			{
				if (int.TryParse(text7, out var result))
				{
					zoneId = result;
				}
			}
			else if (text5.Equals("HostUrl", StringComparison.OrdinalIgnoreCase))
			{
				text2 = UrlRedactor.Redact(text7);
			}
			else if (text5.Equals("ReferrerUrl", StringComparison.OrdinalIgnoreCase))
			{
				text3 = UrlRedactor.Redact(text7);
			}
		}
		if (!flag && !zoneId.HasValue && text2 == null && text3 == null)
		{
			return null;
		}
		return new ZoneInfo
		{
			ZoneId = zoneId,
			Host = text2,
			Referrer = text3
		};
	}

	private static string DecodeText(byte[] content)
	{
		if (content.Length >= 2 && content[0] == byte.MaxValue && content[1] == 254)
		{
			return Encoding.Unicode.GetString(content, 2, content.Length - 2);
		}
		if (content.Length >= 3 && content[0] == 239 && content[1] == 187 && content[2] == 191)
		{
			return Encoding.UTF8.GetString(content, 3, content.Length - 3);
		}
		return Encoding.UTF8.GetString(content);
	}
}
