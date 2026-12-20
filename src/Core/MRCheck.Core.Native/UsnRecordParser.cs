using System;
using System.Collections.Generic;
using System.Text;

namespace MRCheck.Core.Native;

public static class UsnRecordParser
{
	public static (long NextUsn, List<UsnRecord> Records) ParseBuffer(byte[] data, int length)
	{
		List<UsnRecord> list = new List<UsnRecord>();
		if (length <= 8)
		{
			return (NextUsn: 0L, Records: list);
		}
		long item = BitConverter.ToInt64(data, 0);
		int num = 8;
		while (num + 4 <= length)
		{
			int num2 = (int)BitConverter.ToUInt32(data, num);
			if (num2 == 0 || num + num2 > length)
			{
				break;
			}
			if (BitConverter.ToUInt16(data, num + 4) != 2)
			{
				num += num2;
				continue;
			}
			ulong fileRef = BitConverter.ToUInt64(data, num + 8);
			ulong parentRef = BitConverter.ToUInt64(data, num + 16);
			long usn = BitConverter.ToInt64(data, num + 24);
			long ft = BitConverter.ToInt64(data, num + 32);
			uint reason = BitConverter.ToUInt32(data, num + 40);
			uint attributes = BitConverter.ToUInt32(data, num + 52);
			ushort num3 = BitConverter.ToUInt16(data, num + 56);
			ushort num4 = BitConverter.ToUInt16(data, num + 58);
			string fileName = "";
			int num5 = num + num4;
			if (num3 > 0 && num5 + num3 <= length)
			{
				fileName = Encoding.Unicode.GetString(data, num5, num3);
			}
			list.Add(new UsnRecord
			{
				Usn = usn,
				FileName = fileName,
				Reason = reason,
				Reasons = UsnReasons.Decode(reason),
				Timestamp = UsnTime.FromFileTime(ft),
				FileRef = fileRef,
				ParentRef = parentRef,
				Attributes = attributes
			});
			num += num2;
		}
		return (NextUsn: item, Records: list);
	}
}
