using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
internal static class RawNtfsFile
{
	internal readonly record struct ListEntry(uint Type, byte NameLength, long StartVcn, long RecordIndex);

	private sealed class VolumeReader : IRawVolume
	{
		private readonly SafeFileHandle _vol;

		private long _recSize;

		private IReadOnlyList<DataRun> _mftRuns = Array.Empty<DataRun>();

		public long Cluster { get; private set; }

		public VolumeReader(SafeFileHandle vol)
		{
			_vol = vol;
		}

		public void Init()
		{
			byte[] array = Read(0L, 512);
			if (Encoding.ASCII.GetString(array, 3, 4) != "NTFS")
			{
				throw new RawNtfsException("Том не NTFS");
			}
			int num = BitConverter.ToUInt16(array, 11);
			int num2 = array[13];
			Cluster = (long)num * (long)num2;
			if (Cluster <= 0)
			{
				throw new RawNtfsException("Некорректный VBR тома (кластер 0)");
			}
			long num3 = BitConverter.ToInt64(array, 48);
			sbyte b = (sbyte)array[64];
			_recSize = ((b < 0) ? (1L << -b) : (b * Cluster));
			byte[] rec = PrepareRecord(Read(num3 * Cluster, (int)_recSize), "0 ($MFT)");
			int o = FindUnnamedData(rec) ?? throw new RawNtfsException("Не прочитать data-runs $MFT");
			_mftRuns = ParseNonResidentData(rec, o, requireStartAtZero: true).Runs;
			if (_mftRuns.Count == 0)
			{
				throw new RawNtfsException("Не прочитать data-runs $MFT");
			}
		}

		public byte[] ReadRecord(long index)
		{
			long num = index * _recSize;
			long vcn = num / Cluster;
			int num2 = (int)(num % Cluster);
			return Read(VcnToLcn(vcn) * Cluster + num2, (int)_recSize);
		}

		private long VcnToLcn(long vcn)
		{
			foreach (DataRun mftRun in _mftRuns)
			{
				if (vcn >= mftRun.StartVcn && vcn < mftRun.StartVcn + mftRun.Count)
				{
					long num = mftRun.Lcn ?? throw new RawNtfsException($"VCN {vcn} $MFT в разреженном участке");
					return num + (vcn - mftRun.StartVcn);
				}
			}
			throw new RawNtfsException($"VCN {vcn} вне диапазона $MFT");
		}

		public byte[] Read(long off, int len)
		{
			long num = off / 512 * 512;
			int num2 = (int)(off - num);
			int num3 = (int)(((long)num2 + (long)len + 511) / 512 * 512);
			if (!AmcacheInterop.SetFilePointerEx(_vol, num, out var _, 0u))
			{
				throw new RawNtfsException($"SetFilePointerEx ({Marshal.GetLastWin32Error()})");
			}
			byte[] array = new byte[num3];
			uint lpNumberOfBytesRead;
			for (int i = 0; i < num3; i += (int)lpNumberOfBytesRead)
			{
				byte[] array2 = new byte[num3 - i];
				if (!AmcacheInterop.ReadFile(_vol, array2, (uint)(num3 - i), out lpNumberOfBytesRead, IntPtr.Zero))
				{
					throw new RawNtfsException($"ReadFile тома на смещении {num + i} (ошибка {Marshal.GetLastWin32Error()})");
				}
				if (lpNumberOfBytesRead == 0)
				{
					throw new RawNtfsException($"Недочитка тома на смещении {num + i}: {i} из {num3} байт");
				}
				Array.Copy(array2, 0, array, i, (int)lpNumberOfBytesRead);
			}
			byte[] array3 = new byte[len];
			Array.Copy(array, num2, array3, 0, len);
			return array3;
		}
	}

	private const uint AttrList = 32u;

	private const uint AttrData = 128u;

	private const ushort FlagCompressed = 1;

	private const ushort FlagEncrypted = 16384;

	public static void Extract(string path, string dest)
	{
		ulong frn = GetFrn(path);
		string text = Path.GetPathRoot(path) ?? throw new RawNtfsException("Нет корня пути у " + path);
		string text2 = "\\\\.\\" + text.TrimEnd('\\', '/');
		using SafeFileHandle safeFileHandle = UsnInterop.CreateFileW(text2, 2147483648u, 7u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			throw new RawNtfsException($"Не открыть том {text2} (ошибка {Marshal.GetLastWin32Error()})");
		}
		VolumeReader volumeReader = new VolumeReader(safeFileHandle);
		volumeReader.Init();
		DataLayout layout = ReadLayout(volumeReader.ReadRecord((long)(frn & 0xFFFFFFFFFFFFL)), volumeReader.ReadRecord, volumeReader);
		using FileStream output = File.Create(dest);
		CopyData(layout, volumeReader, output);
	}

	internal static DataLayout ReadLayout(byte[] baseRecord, Func<long, byte[]> readRecord, IRawVolume volume)
	{
		byte[] rec = PrepareRecord(baseRecord, "цели");
		int? num = FindAttribute(rec, 32u);
		if (!num.HasValue)
		{
			int o = FindUnnamedData(rec) ?? throw new RawNtfsException("У файла нет безымянного атрибута $DATA");
			return ParseNonResidentData(rec, o, requireStartAtZero: true);
		}
		List<long> list = (from e in ParseAttributeList(ReadAttributeContent(rec, num.Value, volume))
			where e.Type == 128 && e.NameLength == 0
			orderby e.StartVcn
			select e.RecordIndex).Distinct().ToList();
		if (list.Count == 0)
		{
			throw new RawNtfsException("В $ATTRIBUTE_LIST нет $DATA");
		}
		List<(long, DataLayout)> list2 = new List<(long, DataLayout)>();
		foreach (long item3 in list)
		{
			byte[] array = PrepareRecord(readRecord(item3), "расширения");
			foreach (int item4 in AllAttributes(array, 128u))
			{
				if (array[item4 + 9] == 0)
				{
					long item = BitConverter.ToInt64(array, item4 + 16);
					list2.Add((item, ParseNonResidentData(array, item4, requireStartAtZero: false)));
				}
			}
		}
		list2.Sort(((long LowVcn, DataLayout Layout) a, (long LowVcn, DataLayout Layout) b) => a.LowVcn.CompareTo(b.LowVcn));
		if (list2.Count == 0 || list2[0].Item1 != 0L)
		{
			throw new RawNtfsException("$ATTRIBUTE_LIST: не найден первый кусок $DATA (VCN 0)");
		}
		List<DataRun> list3 = new List<DataRun>();
		long num2 = 0L;
		foreach (var (num3, dataLayout) in list2)
		{
			if (num3 != num2)
			{
				throw new RawNtfsException($"$ATTRIBUTE_LIST: разрыв участков (ожидался VCN {num2}, найден {num3})");
			}
			foreach (DataRun run in dataLayout.Runs)
			{
				list3.Add(run);
				num2 = run.StartVcn + run.Count;
			}
		}
		DataLayout item2 = list2[0].Item2;
		return new DataLayout(list3, item2.RealSize, item2.InitializedSize);
	}

	internal static void CopyData(DataLayout layout, IRawVolume volume, Stream output)
	{
		if (layout.RealSize <= 0)
		{
			throw new RawNtfsException("Пустой $DATA у целевого файла");
		}
		byte[] buffer = new byte[1048576];
		long num = 0L;
		foreach (DataRun run in layout.Runs)
		{
			long num2 = layout.RealSize - num;
			if (num2 <= 0)
			{
				break;
			}
			long num3 = Math.Min(run.Count * volume.Cluster, num2);
			long num4 = run.Lcn.GetValueOrDefault() * volume.Cluster;
			long num5 = num3;
			while (num5 > 0)
			{
				int num6 = (int)Math.Min(1048576L, num5);
				if (!run.Lcn.HasValue || num >= layout.InitializedSize)
				{
					output.Write(buffer, 0, num6);
				}
				else
				{
					byte[] array = volume.Read(num4, num6);
					int num7 = (int)Math.Min(num6, layout.InitializedSize - num);
					if (num7 < num6)
					{
						Array.Clear(array, num7, num6 - num7);
					}
					output.Write(array, 0, num6);
				}
				num4 += num6;
				num5 -= num6;
				num += num6;
			}
		}
		if (num != layout.RealSize)
		{
			throw new RawNtfsException($"Участки $DATA короче размера файла: скопировано {num} из {layout.RealSize} байт");
		}
	}

	internal static byte[] PrepareRecord(byte[] raw, string what)
	{
		if (raw.Length < 56 || Encoding.ASCII.GetString(raw, 0, 4) != "FILE")
		{
			throw new RawNtfsException("Запись $MFT " + what + " не FILE");
		}
		byte[] obj = (byte[])raw.Clone();
		Fixup(obj);
		return obj;
	}

	private static void Fixup(byte[] rec)
	{
		int num = BitConverter.ToUInt16(rec, 4);
		int num2 = BitConverter.ToUInt16(rec, 6);
		if (num2 <= 1 || num + num2 * 2 > rec.Length)
		{
			return;
		}
		byte b = rec[num];
		byte b2 = rec[num + 1];
		for (int i = 1; i < num2; i++)
		{
			int num3 = i * 512 - 2;
			if (num3 + 1 < rec.Length)
			{
				if (rec[num3] != b || rec[num3 + 1] != b2)
				{
					throw new RawNtfsException("Запись $MFT не прошла fixup (изменялась во время чтения)");
				}
				rec[num3] = rec[num + i * 2];
				rec[num3 + 1] = rec[num + i * 2 + 1];
				continue;
			}
			break;
		}
	}

	private static IEnumerable<int> AllAttributes(byte[] rec, uint type)
	{
		uint len;
		for (int o = BitConverter.ToUInt16(rec, 20); o + 8 <= rec.Length; o += (int)len)
		{
			uint num = BitConverter.ToUInt32(rec, o);
			if (num == uint.MaxValue)
			{
				break;
			}
			len = BitConverter.ToUInt32(rec, o + 4);
			if (len < 24 || o + len > rec.Length)
			{
				break;
			}
			if (num == type)
			{
				yield return o;
			}
		}
	}

	private static int? FindAttribute(byte[] rec, uint type)
	{
		return AllAttributes(rec, type).Select((Func<int, int?>)((int o) => o)).FirstOrDefault();
	}

	private static int? FindUnnamedData(byte[] rec)
	{
		byte[] rec2 = rec;
		return (from o in AllAttributes(rec2, 128u)
			where rec2[o + 9] == 0
			select o).Select((Func<int, int?>)((int o) => o)).FirstOrDefault();
	}

	private static DataLayout ParseNonResidentData(byte[] rec, int o, bool requireStartAtZero)
	{
		if (rec[o + 8] != 1)
		{
			throw new RawNtfsException("$DATA резидентный (файл внутри записи $MFT) — не поддерживается");
		}
		ushort num = BitConverter.ToUInt16(rec, o + 12);
		if (((uint)num & (true ? 1u : 0u)) != 0)
		{
			throw new RawNtfsException("$DATA сжат (NTFS-сжатие) — копия не собирается");
		}
		if ((num & 0x4000u) != 0)
		{
			throw new RawNtfsException("$DATA зашифрован (EFS) — копия не собирается");
		}
		long num2 = BitConverter.ToInt64(rec, o + 16);
		if (requireStartAtZero && num2 != 0L)
		{
			throw new RawNtfsException("$DATA начинается не с VCN 0");
		}
		long realSize = BitConverter.ToInt64(rec, o + 48);
		long initializedSize = BitConverter.ToInt64(rec, o + 56);
		int num3 = BitConverter.ToUInt16(rec, o + 32);
		int num4 = (int)BitConverter.ToUInt32(rec, o + 4);
		return new DataLayout(ParseRuns(rec, o + num3, o + num4, num2), realSize, initializedSize);
	}

	internal static List<DataRun> ParseRuns(byte[] rec, int start, int end, long startVcn)
	{
		List<DataRun> list = new List<DataRun>();
		long num = 0L;
		long num2 = startVcn;
		int num3 = start;
		while (num3 < end)
		{
			byte b = rec[num3];
			if (b == 0)
			{
				break;
			}
			int num4 = b & 0xF;
			int num5 = (b >> 4) & 0xF;
			num3++;
			if (num4 == 0 || num4 > 8 || num5 > 8 || num3 + num4 + num5 > end)
			{
				throw new RawNtfsException("Битые data-runs в записи $MFT");
			}
			long num6 = 0L;
			for (int i = 0; i < num4; i++)
			{
				num6 |= (long)((ulong)rec[num3 + i] << 8 * i);
			}
			num3 += num4;
			if (num5 == 0)
			{
				list.Add(new DataRun(num2, null, num6));
			}
			else
			{
				long num7 = 0L;
				for (int j = 0; j < num5; j++)
				{
					num7 |= (long)((ulong)rec[num3 + j] << 8 * j);
				}
				if ((rec[num3 + num5 - 1] & 0x80u) != 0 && num5 < 8)
				{
					num7 |= -1L << 8 * num5;
				}
				num3 += num5;
				num += num7;
				if (num < 0)
				{
					throw new RawNtfsException("Отрицательный LCN в data-runs");
				}
				list.Add(new DataRun(num2, num, num6));
			}
			num2 += num6;
		}
		return list;
	}

	private static byte[] ReadAttributeContent(byte[] rec, int o, IRawVolume volume)
	{
		if (rec[o + 8] == 0)
		{
			int num = (int)BitConverter.ToUInt32(rec, o + 16);
			int num2 = BitConverter.ToUInt16(rec, o + 20);
			if (o + num2 + num > rec.Length)
			{
				throw new RawNtfsException("Битый резидентный $ATTRIBUTE_LIST");
			}
			return rec.AsSpan(o + num2, num).ToArray();
		}
		DataLayout dataLayout = ParseNonResidentData(rec, o, requireStartAtZero: true);
		if (dataLayout.RealSize > 4194304)
		{
			throw new RawNtfsException("$ATTRIBUTE_LIST неправдоподобно велик");
		}
		using MemoryStream memoryStream = new MemoryStream();
		CopyData(dataLayout, volume, memoryStream);
		return memoryStream.ToArray();
	}

	internal static List<ListEntry> ParseAttributeList(byte[] content)
	{
		List<ListEntry> list = new List<ListEntry>();
		ushort num;
		for (int i = 0; i + 26 <= content.Length; i += num)
		{
			uint type = BitConverter.ToUInt32(content, i);
			num = BitConverter.ToUInt16(content, i + 4);
			if (num < 26 || i + num > content.Length)
			{
				break;
			}
			list.Add(new ListEntry(type, content[i + 6], BitConverter.ToInt64(content, i + 8), (long)(BitConverter.ToUInt64(content, i + 16) & 0xFFFFFFFFFFFFL)));
		}
		return list;
	}

	private static ulong GetFrn(string path)
	{
		int value = 0;
		for (int i = 0; i < 6; i++)
		{
			using SafeFileHandle safeFileHandle = UsnInterop.CreateFileW(path, 128u, 7u, IntPtr.Zero, 3u, 33554432u, IntPtr.Zero);
			if (safeFileHandle.IsInvalid)
			{
				value = Marshal.GetLastWin32Error();
				Thread.Sleep(150);
				continue;
			}
			if (!UsnInterop.GetFileInformationByHandle(safeFileHandle, out var lpFileInformation))
			{
				throw new RawNtfsException($"GetFileInformationByHandle ({Marshal.GetLastWin32Error()})");
			}
			return ((ulong)lpFileInformation.FileIndexHigh << 32) | lpFileInformation.FileIndexLow;
		}
		throw new RawNtfsException($"Не открыть {path} для чтения FRN (ошибка {value})");
	}
}
