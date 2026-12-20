using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public sealed class VssFileReader
{
	private readonly long _maxBytes;

	public string? LastError { get; private set; }

	public VssFileReader(long maxBytes)
	{
		_maxBytes = maxBytes;
	}

	public string? ReadText(string globalRootPath)
	{
		LastError = null;
		try
		{
			using FileStream fs = new FileStream(globalRootPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			return ReadCapped(fs);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (DirectoryNotFoundException)
		{
			return null;
		}
		catch (Exception ex3)
		{
			try
			{
				using SafeFileHandle safeFileHandle = UsnInterop.CreateFileW(globalRootPath, 2147483648u, 7u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
				if (safeFileHandle.IsInvalid)
				{
					LastError = "managed[" + ex3.GetType().Name + "] + CreateFile invalid handle";
					return null;
				}
				using FileStream fs2 = new FileStream(safeFileHandle, FileAccess.Read);
				return ReadCapped(fs2);
			}
			catch (Exception ex4)
			{
				LastError = $"managed[{ex3.GetType().Name}: {ex3.Message}] + createfile[{ex4.GetType().Name}: {ex4.Message}]";
				return null;
			}
		}
	}

	public IReadOnlyList<string>? ListDirectoryNames(string globalRootDir)
	{
		try
		{
			if (!Directory.Exists(globalRootDir))
			{
				return null;
			}
			return (from n in Directory.EnumerateDirectories(globalRootDir).Select(Path.GetFileName)
				where !string.IsNullOrEmpty(n)
				select (n)).ToList();
		}
		catch (Exception ex)
		{
			LastError = $"listdir[{ex.GetType().Name}: {ex.Message}]";
			return null;
		}
	}

	public bool Exists(string globalRootPath)
	{
		try
		{
			return File.Exists(globalRootPath);
		}
		catch
		{
			return false;
		}
	}

	private string ReadCapped(Stream fs)
	{
		long num = ((_maxBytes > 0) ? _maxBytes : long.MaxValue);
		using MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[65536];
		int num3;
		for (long num2 = 0L; num2 < num; num2 += num3)
		{
			if ((num3 = fs.Read(array, 0, (int)Math.Min(array.Length, num - num2))) <= 0)
			{
				break;
			}
			memoryStream.Write(array, 0, num3);
		}
		return Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
	}
}
