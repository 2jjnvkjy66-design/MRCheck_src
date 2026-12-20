using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class AlternateDataStreams
{
	private const uint GenericRead = 2147483648u;

	private const uint FileShareRead = 1u;

	private const uint FileShareWrite = 2u;

	private const uint OpenExisting = 3u;

	private const uint FileFlagBackupSemantics = 33554432u;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern SafeFileHandle CreateFileW(string lpFileName, uint dwDesiredAccess, uint dwShareMode, nint lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, nint hTemplateFile);

	public static byte[]? TryRead(string path, string streamName, int maxBytes)
	{
		string lpFileName = path + ":" + streamName;
		SafeFileHandle safeFileHandle;
		try
		{
			safeFileHandle = CreateFileW(lpFileName, 2147483648u, 3u, IntPtr.Zero, 3u, 33554432u, IntPtr.Zero);
		}
		catch (Exception)
		{
			return null;
		}
		using (safeFileHandle)
		{
			if (safeFileHandle.IsInvalid)
			{
				return null;
			}
			try
			{
				using FileStream fileStream = new FileStream(safeFileHandle, FileAccess.Read);
				using MemoryStream memoryStream = new MemoryStream();
				byte[] array = new byte[4096];
				int num;
				while (memoryStream.Length < maxBytes && (num = fileStream.Read(array, 0, array.Length)) > 0)
				{
					int count = (int)Math.Min(num, maxBytes - memoryStream.Length);
					memoryStream.Write(array, 0, count);
				}
				return memoryStream.ToArray();
			}
			catch (Exception)
			{
				return null;
			}
		}
	}

	public static bool HasZoneIdentifier(string path)
	{
		return TryRead(path, "Zone.Identifier", 1) != null;
	}
}
