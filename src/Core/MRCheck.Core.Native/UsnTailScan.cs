using System;
using System.Collections.Generic;

namespace MRCheck.Core.Native;

public static class UsnTailScan
{
	public const long DefaultSegmentBytes = 8388608L;

	public static UsnTailScanResult ScanNewestFirst(long firstUsn, long nextUsn, Func<long, UsnChunk?> read, long segmentBytes, Func<bool> outOfBudget, Action<UsnRecord> onRecord)
	{
		if (segmentBytes <= 0)
		{
			segmentBytes = 8388608L;
		}
		long num = nextUsn;
		long coveredFromUsn = nextUsn;
		long num2 = 0L;
		string text = null;
		while (num > firstUsn)
		{
			if (outOfBudget())
			{
				text = "time_budget";
				break;
			}
			long num3 = Math.Max(firstUsn, num - segmentBytes);
			long num4 = num3;
			bool flag = false;
			List<UsnRecord> list = new List<UsnRecord>();
			while (num4 < num)
			{
				UsnChunk usnChunk = read(num4);
				if ((object)usnChunk == null)
				{
					flag = true;
					break;
				}
				bool flag2 = false;
				foreach (UsnRecord record in usnChunk.Records)
				{
					if (record.Usn >= num3)
					{
						if (record.Usn >= num)
						{
							flag2 = true;
							break;
						}
						list.Add(record);
					}
				}
				if (flag2 || usnChunk.NextUsn <= num4)
				{
					break;
				}
				num4 = usnChunk.NextUsn;
			}
			if (flag)
			{
				text = "read_error";
				break;
			}
			foreach (UsnRecord item in list)
			{
				onRecord(item);
			}
			num2 += list.Count;
			coveredFromUsn = num3;
			num = num3;
		}
		return new UsnTailScanResult
		{
			Truncated = (text != null),
			TruncationReason = text,
			CoveredFromUsn = coveredFromUsn,
			RecordsScanned = num2
		};
	}
}
