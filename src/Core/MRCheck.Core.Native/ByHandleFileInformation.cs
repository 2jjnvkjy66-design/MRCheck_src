using System.Runtime.InteropServices;

namespace MRCheck.Core.Native;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct ByHandleFileInformation
{
	public uint FileAttributes;

	public long CreationTime;

	public long LastAccessTime;

	public long LastWriteTime;

	public uint VolumeSerialNumber;

	public uint FileSizeHigh;

	public uint FileSizeLow;

	public uint NumberOfLinks;

	public uint FileIndexHigh;

	public uint FileIndexLow;
}
