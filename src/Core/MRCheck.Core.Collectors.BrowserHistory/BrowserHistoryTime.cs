using System;

namespace MRCheck.Core.Collectors.BrowserHistory;

public static class BrowserHistoryTime
{
	private static readonly DateTime ChromeEpoch = new DateTime(1601, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public static DateTimeOffset? FromChromium(long micros)
	{
		if (micros <= 0)
		{
			return null;
		}
		try
		{
			DateTime dateTime = ChromeEpoch.AddTicks(micros * 10);
			return Plausible(dateTime) ? new DateTimeOffset?(new DateTimeOffset(dateTime, TimeSpan.Zero)) : null;
		}
		catch
		{
			return null;
		}
	}

	public static DateTimeOffset? FromFirefox(long micros)
	{
		if (micros <= 0)
		{
			return null;
		}
		try
		{
			DateTime dateTime = DateTime.UnixEpoch.AddTicks(micros * 10);
			return Plausible(dateTime) ? new DateTimeOffset?(new DateTimeOffset(dateTime, TimeSpan.Zero)) : null;
		}
		catch
		{
			return null;
		}
	}

	private static bool Plausible(DateTime dt)
	{
		int year = dt.Year;
		if (year >= 2000)
		{
			return year <= 2100;
		}
		return false;
	}
}
