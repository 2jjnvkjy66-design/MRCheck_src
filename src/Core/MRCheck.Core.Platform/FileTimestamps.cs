using System;
using System.IO;

namespace MRCheck.Core.Platform;

public static class FileTimestamps
{
	public static Timestamps Of(string path)
	{
		try
		{
			if (!File.Exists(path) && !Directory.Exists(path))
			{
				return new Timestamps(null, null);
			}
			DateTimeOffset value = new DateTimeOffset(File.GetCreationTimeUtc(path));
			return new Timestamps(Modified: new DateTimeOffset(File.GetLastWriteTimeUtc(path)), Created: value);
		}
		catch (Exception)
		{
			return new Timestamps(null, null);
		}
	}
}
