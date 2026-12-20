using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace MRCheck.Core.Native;

internal static class AmcacheInterop
{
	public const int KEY_READ = 131097;

	public const int ERROR_NO_MORE_ITEMS = 259;

	public const uint FILE_BEGIN = 0u;

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetFilePointerEx(SafeFileHandle hFile, long liDistanceToMove, out long lpNewFilePointer, uint dwMoveMethod);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReadFile(SafeFileHandle hFile, byte[] lpBuffer, uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, nint lpOverlapped);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	public static extern int RegLoadAppKeyW(string lpFile, out nint phkResult, int samDesired, int dwOptions, int reserved);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	public static extern int RegEnumKeyExW(nint hKey, uint dwIndex, char[] lpName, ref uint lpcchName, nint lpReserved, char[]? lpClass, nint lpcchClass, out long lastWriteTime);
}
