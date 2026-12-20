using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MRCheck.Core.Collectors.Usb;

public static class UsbHistory
{
	public static UsbHistoryResult Build(IReadOnlyList<UsbDeviceRaw> raw, DateTimeOffset? bootTime)
	{
		List<UsbDevice> devices = (from d in raw.Select(delegate(UsbDeviceRaw r)
			{
				var (vendor, product, revision) = ParseClassKey(r.ClassKey);
				return new UsbDevice
				{
					Vendor = vendor,
					Product = product,
					Revision = revision,
					FriendlyName = (string.IsNullOrWhiteSpace(r.FriendlyName) ? null : r.FriendlyName),
					FirstConnect = FromFileTime(r.FirstInstall),
					LastConnect = FromFileTime(r.LastArrival),
					LastRemoval = FromFileTime(r.LastRemoval),
					DatesReason = ReasonFor(r.Access)
				};
			})
			orderby d.LastConnect ?? DateTimeOffset.MinValue descending
			select d).ToList();
		return new UsbHistoryResult
		{
			Accessible = true,
			SystemBootTime = bootTime,
			Devices = devices
		};
	}

	public static string? ReasonFor(UsbDateAccess access)
	{
		return access switch
		{
			UsbDateAccess.AccessDenied => "нет доступа к свойствам устройства", 
			UsbDateAccess.DeviceAbsent => "устройство отсутствует в системе", 
			_ => null, 
		};
	}

	public static (string? Vendor, string? Product, string? Revision) ParseClassKey(string classKey)
	{
		string item = null;
		string item2 = null;
		string item3 = null;
		string[] array = classKey.Split('&');
		foreach (string text in array)
		{
			if (text.StartsWith("Ven_", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = text;
				item = Clean(text2.Substring(4, text2.Length - 4));
			}
			else if (text.StartsWith("Prod_", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = text;
				item2 = Clean(text2.Substring(5, text2.Length - 5));
			}
			else if (text.StartsWith("Rev_", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = text;
				item3 = Clean(text2.Substring(4, text2.Length - 4));
			}
		}
		return (Vendor: item, Product: item2, Revision: item3);
		static string? Clean(string s)
		{
			string text3 = s.Replace('_', ' ').Trim();
			if (text3.Length != 0)
			{
				return text3;
			}
			return null;
		}
	}

	public static DateTimeOffset? FromFileTime(byte[]? bytes)
	{
		if (bytes == null || bytes.Length != 8)
		{
			return null;
		}
		long num = BitConverter.ToInt64(bytes, 0);
		if (num <= 0)
		{
			return null;
		}
		try
		{
			return new DateTimeOffset(DateTime.FromFileTimeUtc(num), TimeSpan.Zero);
		}
		catch (ArgumentOutOfRangeException)
		{
			return null;
		}
	}

	internal static long? ParseTicks(string? s)
	{
		if (!long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}
}
