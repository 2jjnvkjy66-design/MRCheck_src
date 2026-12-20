using System;
using System.IO;
using System.Text;

namespace MRCheck.Core.Platform;

public static class TextFiles
{
	public static string? Read(string path, int limit = 8000000)
	{
		try
		{
			using StreamReader streamReader = new StreamReader(path, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
			char[] array = new char[limit];
			int length = streamReader.Read(array, 0, limit);
			return new string(array, 0, length);
		}
		catch (Exception)
		{
			return null;
		}
	}
}
