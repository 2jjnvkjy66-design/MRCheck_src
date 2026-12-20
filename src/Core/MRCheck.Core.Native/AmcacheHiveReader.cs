using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using MRCheck.Core.Collectors.Amcache;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class AmcacheHiveReader
{
	public static readonly string DefaultHivePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "appcompat", "Programs", "Amcache.hve");

	private const int ExtractAttempts = 3;

	public static AmcacheReadResult Read(string? hivePath = null)
	{
		string path = hivePath ?? DefaultHivePath;
		string text = Path.Combine(Path.GetTempPath(), "mrcheck-amcache-" + Guid.NewGuid().ToString("N"));
		try
		{
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, "Amcache.hve");
			string text3 = null;
			for (int i = 1; i <= 3; i++)
			{
				try
				{
					RawNtfsFile.Extract(path, text2);
				}
				catch (RawNtfsException ex)
				{
					return Fail("Куст Amcache.hve не скопирован", ex.Message);
				}
				catch (Exception ex2)
				{
					return Fail("Куст Amcache.hve недоступен", ex2.Message);
				}
				text3 = CheckHiveIntegrity(File.ReadAllBytes(text2));
				if (text3 == null)
				{
					break;
				}
				if (i < 3)
				{
					Thread.Sleep(300 * i);
				}
			}
			if (text3 != null)
			{
				return Fail("Копия куста Amcache.hve не прошла проверку целостности", text3);
			}
			try
			{
				MarkCleanFile(text2);
			}
			catch (Exception ex3)
			{
				return Fail("Не удалось подготовить копию куста", ex3.Message);
			}
			nint phkResult;
			int num = AmcacheInterop.RegLoadAppKeyW(text2, out phkResult, 131097, 0, 0);
			if (num != 0)
			{
				return Fail("Куст Amcache.hve не разобрался", "RegLoadAppKey rc=" + num);
			}
			using RegistryKey registryKey = RegistryKey.FromHandle(new SafeRegistryHandle(phkResult, ownsHandle: true));
			RegistryKey registryKey2 = registryKey.OpenSubKey("Root");
			RegistryKey root = registryKey2 ?? registryKey;
			try
			{
				List<AmcacheRawFile> files = ReadFiles(root);
				List<AmcacheRawDriver> drivers = ReadDrivers(root);
				return new AmcacheReadResult(Available: true, null, null, files, drivers);
			}
			finally
			{
				registryKey2?.Dispose();
			}
		}
		catch (Exception ex4)
		{
			return Fail("Не удалось прочитать AmCache", ex4.Message);
		}
		finally
		{
			try
			{
				if (Directory.Exists(text))
				{
					Directory.Delete(text, recursive: true);
				}
			}
			catch
			{
			}
		}
	}

	public static string? CheckHiveIntegrity(byte[] hive)
	{
		if (hive.Length < 4096)
		{
			return "файл короче заголовка куста";
		}
		if (Encoding.ASCII.GetString(hive, 0, 4) != "regf")
		{
			return "нет сигнатуры regf";
		}
		uint num = 0u;
		for (int i = 0; i < 508; i += 4)
		{
			num ^= BitConverter.ToUInt32(hive, i);
		}
		if (num == 0)
		{
			num = 1u;
		}
		if (num == uint.MaxValue)
		{
			num = 4294967294u;
		}
		if (num != BitConverter.ToUInt32(hive, 508))
		{
			return "контрольная сумма заголовка не сходится";
		}
		long num2 = BitConverter.ToUInt32(hive, 40);
		if (num2 == 0L || num2 % 4096 != 0L)
		{
			return $"некорректный размер данных куста ({num2})";
		}
		if (4096 + num2 > hive.Length)
		{
			return "данные куста длиннее файла";
		}
		long num5;
		for (long num3 = 0L; num3 < num2; num3 += num5)
		{
			int num4 = (int)(4096 + num3);
			if (Encoding.ASCII.GetString(hive, num4, 4) != "hbin")
			{
				return $"нет блока hbin на смещении {num3}";
			}
			if (BitConverter.ToUInt32(hive, num4 + 4) != num3)
			{
				return $"блок hbin на смещении {num3} указывает на другое место";
			}
			num5 = BitConverter.ToUInt32(hive, num4 + 8);
			if (num5 == 0L || num5 % 4096 != 0L || num3 + num5 > num2)
			{
				return $"некорректный размер hbin на смещении {num3}";
			}
		}
		return null;
	}

	private static AmcacheReadResult Fail(string reason, string? error = null)
	{
		return new AmcacheReadResult(Available: false, reason, error, Array.Empty<AmcacheRawFile>(), Array.Empty<AmcacheRawDriver>());
	}

	private static void MarkCleanFile(string copyPath)
	{
		byte[] array = File.ReadAllBytes(copyPath);
		if (MarkCleanBytes(array))
		{
			File.WriteAllBytes(copyPath, array);
		}
	}

	public static bool MarkCleanBytes(byte[] hive)
	{
		if (hive.Length < 512)
		{
			return false;
		}
		if (Encoding.ASCII.GetString(hive, 0, 4) != "regf")
		{
			return false;
		}
		uint num = BitConverter.ToUInt32(hive, 4);
		uint num2 = BitConverter.ToUInt32(hive, 8);
		if (num == num2)
		{
			return false;
		}
		BitConverter.GetBytes(num).CopyTo(hive, 8);
		uint num3 = 0u;
		for (int i = 0; i < 508; i += 4)
		{
			num3 ^= BitConverter.ToUInt32(hive, i);
		}
		if (num3 == 0)
		{
			num3 = 1u;
		}
		if (num3 == uint.MaxValue)
		{
			num3 = 4294967294u;
		}
		BitConverter.GetBytes(num3).CopyTo(hive, 508);
		return true;
	}

	private static List<AmcacheRawFile> ReadFiles(RegistryKey root)
	{
		List<AmcacheRawFile> list = new List<AmcacheRawFile>();
		using RegistryKey registryKey = root.OpenSubKey("InventoryApplicationFile");
		if (registryKey == null)
		{
			return list;
		}
		foreach (var (name, ft) in EnumSubKeys(registryKey))
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey(name);
			if (registryKey2 != null)
			{
				string text = GetStr(registryKey2, "LowerCaseLongPath") ?? "";
				if (text.Length != 0)
				{
					list.Add(new AmcacheRawFile(text, ExtractSha1(GetStr(registryKey2, "FileId")), GetLong(registryKey2, "Size"), GetStr(registryKey2, "Publisher"), GetStr(registryKey2, "ProductName"), GetStr(registryKey2, "BinaryType"), GetStr(registryKey2, "ProgramId"), SafeFileTime(ft), GetStr(registryKey2, "LinkDate")));
				}
			}
		}
		return list;
	}

	private static List<AmcacheRawDriver> ReadDrivers(RegistryKey root)
	{
		List<AmcacheRawDriver> list = new List<AmcacheRawDriver>();
		using RegistryKey registryKey = root.OpenSubKey("InventoryDriverBinary");
		if (registryKey == null)
		{
			return list;
		}
		foreach (var (text, ft) in EnumSubKeys(registryKey))
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
			if (registryKey2 != null)
			{
				string str = GetStr(registryKey2, "DriverName");
				list.Add(new AmcacheRawDriver(string.IsNullOrEmpty(str) ? text : str, ParseBool(GetStr(registryKey2, "DriverSigned")), ParseBool(GetStr(registryKey2, "DriverIsKernelMode")).GetValueOrDefault(), GetStr(registryKey2, "DriverCompany"), GetStr(registryKey2, "DriverVersion"), SafeFileTime(ft)));
			}
		}
		return list;
	}

	private static IEnumerable<(string name, long ft)> EnumSubKeys(RegistryKey key)
	{
		nint raw = key.Handle.DangerousGetHandle();
		uint i = 0u;
		while (true)
		{
			char[] array = new char[512];
			uint lpcchName = (uint)array.Length;
			if (AmcacheInterop.RegEnumKeyExW(raw, i, array, ref lpcchName, IntPtr.Zero, null, IntPtr.Zero, out var lastWriteTime) != 0)
			{
				break;
			}
			yield return (name: new string(array, 0, (int)lpcchName), ft: lastWriteTime);
			i++;
		}
	}

	private static string? ExtractSha1(string? fileId)
	{
		if (string.IsNullOrEmpty(fileId) || fileId.Length < 44)
		{
			return null;
		}
		string text = fileId.Substring(fileId.Length - 40).ToLowerInvariant();
		if (!text.All(Uri.IsHexDigit))
		{
			return null;
		}
		return text;
	}

	private static bool? ParseBool(string? s)
	{
		if (!(s == "1"))
		{
			if (s == "0")
			{
				return false;
			}
			bool result;
			return bool.TryParse(s, out result) ? new bool?(result) : null;
		}
		return true;
	}

	private static DateTime? SafeFileTime(long ft)
	{
		if (ft <= 0)
		{
			return null;
		}
		try
		{
			return DateTime.FromFileTimeUtc(ft);
		}
		catch
		{
			return null;
		}
	}

	private static string? GetStr(RegistryKey k, string name)
	{
		try
		{
			return k.GetValue(name)?.ToString();
		}
		catch
		{
			return null;
		}
	}

	private static long GetLong(RegistryKey k, string name)
	{
		try
		{
			object value = k.GetValue(name);
			long result;
			return (value is long num) ? num : ((value is int num2) ? num2 : ((!(value is uint num3)) ? (long.TryParse(value?.ToString(), out result) ? result : 0) : num3));
		}
		catch
		{
			return 0L;
		}
	}
}
