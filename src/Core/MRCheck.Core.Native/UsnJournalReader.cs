using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class UsnJournalReader
{
	public sealed record ScanOutcome(List<UsnRecord> Hits, List<UsnRecord> DeletedAccountDirs, UsnJournalMeta Meta, UsnTailScanResult Scan, int DroppedOutsideSteam);

	private const int ERROR_INVALID_PARAMETER = 87;

	public static ScanOutcome ScanEvents(string letter, IReadOnlyList<string> nameFilters, SteamDirRefs steam, TimeSpan budget, long segmentBytes = 8388608L)
	{
		uint mask = 13056u;
		SafeFileHandle handle = OpenVolume(letter);
		UsnJournalMeta meta;
		byte[] outBuf;
		bool firstCall;
		try
		{
			meta = QueryJournal(handle);
			UsnEventAccumulator usnEventAccumulator = new UsnEventAccumulator(nameFilters, steam);
			outBuf = new byte[1048576];
			Stopwatch deadline = Stopwatch.StartNew();
			firstCall = true;
			UsnTailScanResult scan = UsnTailScan.ScanNewestFirst(meta.FirstUsn, meta.NextUsn, Read, segmentBytes, () => deadline.Elapsed > budget, usnEventAccumulator.Add);
			var (hits, deletedAccountDirs, droppedOutsideSteam) = usnEventAccumulator.Finish();
			return new ScanOutcome(hits, deletedAccountDirs, meta with
			{
				EarliestRecord = usnEventAccumulator.Earliest,
				LatestRecord = usnEventAccumulator.Latest
			}, scan, droppedOutsideSteam);
		}
		finally
		{
			if (handle != null)
			{
				((IDisposable)handle).Dispose();
			}
		}
		UsnChunk? Read(long startUsn)
		{
			int err;
			UsnChunk? usnChunk = ReadChunk(handle, meta.JournalId, mask, startUsn, outBuf, out err);
			if ((object)usnChunk == null && firstCall)
			{
				throw new UsnUnavailableException($"READ_USN_JOURNAL failed (код {err})");
			}
			firstCall = false;
			return usnChunk;
		}
	}

	public static ulong? TryGetFileReferenceNumber(string directoryPath)
	{
		using SafeFileHandle safeFileHandle = UsnInterop.CreateFileW(directoryPath, 128u, 7u, IntPtr.Zero, 3u, 33554432u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			return null;
		}
		if (!UsnInterop.GetFileInformationByHandle(safeFileHandle, out var lpFileInformation))
		{
			return null;
		}
		return ((ulong)lpFileInformation.FileIndexHigh << 32) | lpFileInformation.FileIndexLow;
	}

	private static SafeFileHandle OpenVolume(string letter)
	{
		SafeFileHandle safeFileHandle = UsnInterop.CreateFileW("\\\\.\\" + letter + ":", 2147483648u, 3u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			throw new UsnUnavailableException($"не удалось открыть том {letter}: (код {lastWin32Error}) — нужны права администратора");
		}
		return safeFileHandle;
	}

	private static UsnJournalMeta QueryJournal(SafeFileHandle handle)
	{
		byte[] array = new byte[80];
		if (!UsnInterop.DeviceIoControl(handle, 590068u, null, 0u, array, (uint)array.Length, out var _, IntPtr.Zero))
		{
			throw new UsnUnavailableException($"QUERY_USN_JOURNAL failed (код {Marshal.GetLastWin32Error()})");
		}
		UsnJournalMeta result = default(UsnJournalMeta);
		result.JournalId = BitConverter.ToUInt64(array, 0);
		result.FirstUsn = BitConverter.ToInt64(array, 8);
		result.NextUsn = BitConverter.ToInt64(array, 16);
		result.LowestValidUsn = BitConverter.ToInt64(array, 24);
		result.MaxUsn = BitConverter.ToInt64(array, 32);
		result.MaxSizeBytes = BitConverter.ToUInt64(array, 40);
		result.AllocationDelta = BitConverter.ToUInt64(array, 48);
		return result;
	}

	private static UsnChunk? ReadChunk(SafeFileHandle handle, ulong journalId, uint reasonMask, long startUsn, byte[] outBuf, out int err)
	{
		err = 0;
		long[] array = new long[2]
		{
			startUsn,
			startUsn & -4096
		};
		foreach (long num in array)
		{
			byte[] array2 = BuildReadInput(num, reasonMask, journalId);
			if (UsnInterop.DeviceIoControl(handle, 590011u, array2, (uint)array2.Length, outBuf, (uint)outBuf.Length, out var lpBytesReturned, IntPtr.Zero))
			{
				int num2 = (int)lpBytesReturned;
				if (num2 < 8)
				{
					return new UsnChunk(num, Array.Empty<UsnRecord>());
				}
				var (nextUsn, records) = UsnRecordParser.ParseBuffer(outBuf, num2);
				return new UsnChunk(nextUsn, records);
			}
			err = Marshal.GetLastWin32Error();
			if (err != 87 || num == (startUsn & -4096))
			{
				break;
			}
		}
		return null;
	}

	private static byte[] BuildReadInput(long startUsn, uint reasonMask, ulong journalId)
	{
		byte[] array = new byte[40];
		BitConverter.GetBytes(startUsn).CopyTo(array, 0);
		BitConverter.GetBytes(reasonMask).CopyTo(array, 8);
		BitConverter.GetBytes(0u).CopyTo(array, 12);
		BitConverter.GetBytes(0uL).CopyTo(array, 16);
		BitConverter.GetBytes(0uL).CopyTo(array, 24);
		BitConverter.GetBytes(journalId).CopyTo(array, 32);
		return array;
	}
}
