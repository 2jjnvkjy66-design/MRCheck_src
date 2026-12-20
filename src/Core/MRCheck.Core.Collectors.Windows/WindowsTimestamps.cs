using System;

namespace MRCheck.Core.Collectors.Windows;

public static class WindowsTimestamps
{
	public const long FiletimeMagnitudeThreshold = 100000000000000L;

	public static DateTimeOffset? FromUnixSeconds(long v)
	{
		if (v > 0)
		{
			return DateTimeOffset.FromUnixTimeSeconds(v);
		}
		return null;
	}

	public static DateTimeOffset? FromFileTime(long v)
	{
		if (v > 0)
		{
			return new DateTimeOffset(DateTime.FromFileTimeUtc(v));
		}
		return null;
	}

	public static DateTimeOffset? FromRegistryValue(long v)
	{
		if (v > 0)
		{
			if (v < 100000000000000L)
			{
				return FromUnixSeconds(v);
			}
			return FromFileTime(v);
		}
		return null;
	}
}
