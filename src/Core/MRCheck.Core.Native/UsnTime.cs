using System;

namespace MRCheck.Core.Native;

public static class UsnTime
{
	public static DateTimeOffset? FromFileTime(long ft)
	{
		if (ft <= 0)
		{
			return null;
		}
		try
		{
			return new DateTimeOffset(DateTime.FromFileTimeUtc(ft));
		}
		catch (Exception)
		{
			return null;
		}
	}
}
