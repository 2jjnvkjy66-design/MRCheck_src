using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class DosDeviceMap
{
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern uint QueryDosDeviceW(string lpDeviceName, [Out] StringBuilder lpTargetPath, uint ucchMax);

	public static IReadOnlyDictionary<string, string> Build()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		try
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			for (char c = 'A'; c <= 'Z'; c = (char)(c + 1))
			{
				char reference = c;
				ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(ref reference);
				char reference2 = ':';
				string text = string.Concat(readOnlySpan, new ReadOnlySpan<char>(ref reference2));
				stringBuilder.Clear();
				if (QueryDosDeviceW(text, stringBuilder, (uint)stringBuilder.Capacity) != 0)
				{
					string text2 = stringBuilder.ToString();
					if (!string.IsNullOrEmpty(text2))
					{
						dictionary[text2.ToLowerInvariant()] = text;
					}
				}
			}
		}
		catch
		{
		}
		return dictionary;
	}
}
