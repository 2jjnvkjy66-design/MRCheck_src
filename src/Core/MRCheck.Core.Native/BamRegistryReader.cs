using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using MRCheck.Core.Collectors.Bam;
using Microsoft.Win32;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class BamRegistryReader
{
	public sealed record ReadResult
	{
		public bool Available { get; set; }

		public string? Reason { get; set; }

		public string? Error { get; set; }

		public IReadOnlyList<BamRawRow> Rows { get; set; } = Array.Empty<BamRawRow>();


		public bool DamPresent { get; set; }
	}

	private const string BamPath = "SYSTEM\\CurrentControlSet\\Services\\bam\\State\\UserSettings";

	private const string DamPath = "SYSTEM\\CurrentControlSet\\Services\\dam\\State\\UserSettings";

	private static readonly HashSet<string> ServiceValues = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Version", "SequenceNumber" };

	public static ReadResult Read()
	{
		try
		{
			List<BamRawRow> rows = new List<BamRawRow>();
			bool num = ReadBranch("SYSTEM\\CurrentControlSet\\Services\\bam\\State\\UserSettings", rows);
			bool flag = ReadBranch("SYSTEM\\CurrentControlSet\\Services\\dam\\State\\UserSettings", rows);
			if (!num && !flag)
			{
				return new ReadResult
				{
					Available = false,
					Reason = "Ветка BAM/DAM недоступна (нет прав администратора или ключ отсутствует)"
				};
			}
			return new ReadResult
			{
				Available = true,
				Rows = rows,
				DamPresent = flag
			};
		}
		catch (Exception ex)
		{
			return new ReadResult
			{
				Available = false,
				Reason = "Не удалось прочитать BAM/DAM",
				Error = ex.Message
			};
		}
	}

	private static bool ReadBranch(string path, List<BamRawRow> rows)
	{
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Default);
		using RegistryKey registryKey2 = registryKey.OpenSubKey(path);
		if (registryKey2 == null)
		{
			return false;
		}
		string[] subKeyNames = registryKey2.GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			using RegistryKey registryKey3 = registryKey2.OpenSubKey(text);
			if (registryKey3 == null)
			{
				continue;
			}
			string[] valueNames = registryKey3.GetValueNames();
			foreach (string text2 in valueNames)
			{
				if (string.IsNullOrEmpty(text2) || ServiceValues.Contains(text2) || !(registryKey3.GetValue(text2) is byte[] array) || array.Length < 8)
				{
					continue;
				}
				long num = BitConverter.ToInt64(array, 0);
				if (num > 0)
				{
					DateTime lastRunUtc;
					try
					{
						lastRunUtc = DateTime.FromFileTimeUtc(num);
					}
					catch
					{
						continue;
					}
					rows.Add(new BamRawRow(text2, text, lastRunUtc));
				}
			}
		}
		return true;
	}
}
