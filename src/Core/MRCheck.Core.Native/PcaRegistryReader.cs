using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using MRCheck.Core.Collectors.Pca;
using Microsoft.Win32;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class PcaRegistryReader
{
	public sealed record ReadResult
	{
		public bool Available { get; set; }

		public string? Reason { get; set; }

		public string? Error { get; set; }

		public IReadOnlyList<PcaRawRow> Rows { get; set; } = Array.Empty<PcaRawRow>();

	}

	private const string Root = "Software\\Microsoft\\Windows NT\\CurrentVersion\\AppCompatFlags\\Compatibility Assistant\\Store";

	public static ReadResult Read()
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Default);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Windows NT\\CurrentVersion\\AppCompatFlags\\Compatibility Assistant\\Store");
			if (registryKey2 == null)
			{
				return new ReadResult
				{
					Available = false,
					Reason = "Ключ Compatibility Assistant Store не найден"
				};
			}
			List<PcaRawRow> list = new List<PcaRawRow>();
			string[] valueNames = registryKey2.GetValueNames();
			foreach (string text in valueNames)
			{
				if (IsRootedPath(text))
				{
					list.Add(new PcaRawRow(text));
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
				Reason = "Не удалось прочитать PCA",
				Error = ex.Message
			};
		}
	}

	private static bool IsRootedPath(string name)
	{
		if (name.Length > 3 && name[1] == ':' && (name[2] == '\\' || name[2] == '/'))
		{
			return char.IsLetter(name[0]);
		}
		return false;
	}
}
