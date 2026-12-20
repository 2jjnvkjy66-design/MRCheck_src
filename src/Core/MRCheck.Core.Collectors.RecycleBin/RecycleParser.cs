using System;
using System.IO;
using System.Linq;
using System.Text;

namespace MRCheck.Core.Collectors.RecycleBin;

public static class RecycleParser
{
	public static RecycleEntry? Parse(byte[] data)
	{
		if (data.Length < 28)
		{
			return null;
		}
		long num = BitConverter.ToInt64(data, 0);
		long size = BitConverter.ToInt64(data, 8);
		long num2 = BitConverter.ToInt64(data, 16);
		byte[] bytes;
		if (num == 2)
		{
			int val = checked((int)(BitConverter.ToUInt32(data, 24) * 2));
			int val2 = Math.Max(0, data.Length - 28);
			bytes = data.Skip(28).Take(Math.Min(val, val2)).ToArray();
		}
		else
		{
			bytes = data.Skip(24).Take(Math.Min(520, Math.Max(0, data.Length - 24))).ToArray();
		}
		string @string = Encoding.Unicode.GetString(bytes);
		int num3 = @string.IndexOf('\0');
		string originalPath = ((num3 >= 0) ? @string.Substring(0, num3) : @string);
		DateTimeOffset? deletedAt = null;
		if (num2 > 0)
		{
			try
			{
				deletedAt = new DateTimeOffset(DateTime.FromFileTimeUtc(num2));
			}
			catch (Exception)
			{
				deletedAt = null;
			}
		}
		return new RecycleEntry
		{
			OriginalPath = originalPath,
			Size = size,
			DeletedAt = deletedAt
		};
	}

	public static RecycleEntry? ParseFile(string path)
	{
		try
		{
			return Parse(ReadUpTo(path, 2048));
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static byte[] ReadUpTo(string path, int max)
	{
		using FileStream fileStream = File.OpenRead(path);
		byte[] array = new byte[max];
		int num = fileStream.Read(array, 0, max);
		return (num == max) ? array : array[..num];
	}
}
