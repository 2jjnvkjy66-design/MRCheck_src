using System;

namespace MRCheck.Core.Collectors.Windows;

public static class WindowsAge
{
	public static (DateTimeOffset Date, int AgeDays) FromEpoch(long epochSeconds, DateTimeOffset now)
	{
		DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(epochSeconds);
		int item = (int)(now - dateTimeOffset).TotalDays;
		return (Date: dateTimeOffset, AgeDays: item);
	}
}
