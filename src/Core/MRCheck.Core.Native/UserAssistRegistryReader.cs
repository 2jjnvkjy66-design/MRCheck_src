using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using MRCheck.Core.Collectors.UserAssist;
using Microsoft.Win32;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class UserAssistRegistryReader
{
	public sealed record ReadResult
	{
		public bool Available { get; set; }

		public string? Reason { get; set; }

		public string? Error { get; set; }

		public IReadOnlyList<UserAssistRawRow> Rows { get; set; } = Array.Empty<UserAssistRawRow>();

	}

	private const string Root = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\UserAssist";

	private const string ShortcutGuid = "F4E57C4B-2036-45F0-A9AB-443BCFE33D9F";

	public static ReadResult Read()
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Default);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\UserAssist");
			if (registryKey2 == null)
			{
				return new ReadResult
				{
					Available = false,
					Reason = "Ключ UserAssist не найден"
				};
			}
			List<UserAssistRawRow> list = new List<UserAssistRawRow>();
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				bool isShortcut = text.Trim('{', '}').Equals("F4E57C4B-2036-45F0-A9AB-443BCFE33D9F", StringComparison.OrdinalIgnoreCase);
				using RegistryKey registryKey3 = registryKey2.OpenSubKey(text + "\\Count");
				if (registryKey3 == null)
				{
					continue;
				}
				string[] valueNames = registryKey3.GetValueNames();
				foreach (string text2 in valueNames)
				{
					if (string.IsNullOrEmpty(text2))
					{
						continue;
					}
					string text3 = Rot13(text2);
					if (text3.StartsWith("UEME_", StringComparison.OrdinalIgnoreCase) || !(registryKey3.GetValue(text2) is byte[] array) || array.Length < 68)
					{
						continue;
					}
					int num = BitConverter.ToInt32(array, 4);
					if (num < 0)
					{
						num = 0;
					}
					long num2 = BitConverter.ToInt64(array, 60);
					DateTime? lastRunUtc = null;
					if (num2 > 0)
					{
						try
						{
							DateTime value = DateTime.FromFileTimeUtc(num2);
							if (value.Year >= 2000 && value.Year <= 2100)
							{
								lastRunUtc = value;
							}
						}
						catch
						{
						}
					}
					list.Add(new UserAssistRawRow(text3, num, lastRunUtc, isShortcut));
				}
			}
			return new ReadResult
			{
				Available = true,
				Rows = list
			};
		}
		catch (Exception ex)
		{
			return new ReadResult
			{
				Available = false,
				Reason = "Не удалось прочитать UserAssist",
				Error = ex.Message
			};
		}
	}

	private static string Rot13(string s)
	{
		char[] array = s.ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			char c = array[i];
			if (c >= 'A' && c <= 'Z')
			{
				array[i] = (char)(65 + (c - 65 + 13) % 26);
			}
			else if (c >= 'a' && c <= 'z')
			{
				array[i] = (char)(97 + (c - 97 + 13) % 26);
			}
		}
		return new string(array);
	}
}
