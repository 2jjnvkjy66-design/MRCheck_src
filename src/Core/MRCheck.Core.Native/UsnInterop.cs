using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace MRCheck.Core.Native;

internal static class UsnInterop
{
	public const uint GENERIC_READ = 2147483648u;

	public const uint FILE_READ_ATTRIBUTES = 128u;

	public const uint FILE_SHARE_READ = 1u;

	public const uint FILE_SHARE_WRITE = 2u;

	public const uint FILE_SHARE_DELETE = 4u;

	public const uint OPEN_EXISTING = 3u;

	public const uint FILE_FLAG_BACKUP_SEMANTICS = 33554432u;

	public const uint FILE_ATTRIBUTE_DIRECTORY = 16u;

	public const uint FSCTL_QUERY_USN_JOURNAL = 590068u;

	public const uint FSCTL_READ_USN_JOURNAL = 590011u;

	public const uint USN_REASON_FILE_DELETE = 512u;

	public const uint USN_REASON_RENAME_OLD_NAME = 4096u;

	public const uint USN_REASON_FILE_CREATE = 256u;

	public const uint USN_REASON_RENAME_NEW_NAME = 8192u;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern SafeFileHandle CreateFileW(string lpFileName, uint dwDesiredAccess, uint dwShareMode, nint lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, nint hTemplateFile);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool DeviceIoControl(SafeFileHandle hDevice, uint dwIoControlCode, byte[]? lpInBuffer, uint nInBufferSize, byte[] lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, nint lpOverlapped);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetFileInformationByHandle(SafeFileHandle hFile, out ByHandleFileInformation lpFileInformation);
}
