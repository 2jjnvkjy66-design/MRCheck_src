using System;
using System.Collections.Generic;

namespace MRCheck.Core.Signing;

public static class SignaturePriority
{
	public static readonly IReadOnlyList<string> HotMarkers = new string[4] { "\\downloads\\", "\\desktop\\", "\\temp\\", "\\tmp\\" };

	public static int LocationTier(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return 1;
		}
		string text = path.ToLowerInvariant().Replace('/', '\\');
		foreach (string hotMarker in HotMarkers)
		{
			if (text.Contains(hotMarker, StringComparison.Ordinal))
			{
				return 0;
			}
		}
		string text2;
		if (text.Length <= 2 || text[1] != ':')
		{
			text2 = text;
		}
		else
		{
			string text3 = text;
			text2 = text3.Substring(2, text3.Length - 2).TrimStart('\\');
		}
		string text4 = text2;
		if (text4.Length > 0 && !text4.Contains('\\', StringComparison.Ordinal))
		{
			return 0;
		}
		return 1;
	}
}
