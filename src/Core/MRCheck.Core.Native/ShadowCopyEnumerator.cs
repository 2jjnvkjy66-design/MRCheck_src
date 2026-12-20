using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Runtime.Versioning;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class ShadowCopyEnumerator
{
	public static string? GetVolumeDeviceId(string driveLetter)
	{
		string text = driveLetter.TrimEnd(':', '\\') + ":";
		using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(new ManagementScope("\\\\.\\root\\cimv2"), new ObjectQuery("SELECT DeviceID, DriveLetter FROM Win32_Volume WHERE DriveLetter = '" + text + "'"));
		using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator())
		{
			if (managementObjectEnumerator.MoveNext())
			{
				ManagementBaseObject current = managementObjectEnumerator.Current;
				using (current)
				{
					return current["DeviceID"]?.ToString();
				}
			}
		}
		return null;
	}

	public static IReadOnlyList<ShadowCopyInfo> Enumerate(string? volumeDeviceId)
	{
		List<ShadowCopyInfo> list = new List<ShadowCopyInfo>();
		using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(new ManagementScope("\\\\.\\root\\cimv2"), new ObjectQuery("SELECT DeviceObject, InstallDate, VolumeName FROM Win32_ShadowCopy"));
		foreach (ManagementBaseObject item in managementObjectSearcher.Get())
		{
			using (item)
			{
				string text = item["DeviceObject"]?.ToString();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string text2 = item["VolumeName"]?.ToString();
				if (!string.IsNullOrEmpty(volumeDeviceId) && !string.Equals(Trim(text2), Trim(volumeDeviceId), StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				DateTimeOffset? installDate = null;
				string text3 = item["InstallDate"]?.ToString();
				if (!string.IsNullOrEmpty(text3))
				{
					try
					{
						installDate = new DateTimeOffset(ManagementDateTimeConverter.ToDateTime(text3).ToUniversalTime(), TimeSpan.Zero);
					}
					catch
					{
					}
				}
				list.Add(new ShadowCopyInfo(text, installDate, text2));
			}
		}
		return list.OrderByDescending((ShadowCopyInfo s) => s.InstallDate ?? DateTimeOffset.MinValue).ToList();
	}

	private static string? Trim(string? volume)
	{
		return volume?.TrimEnd('\\');
	}
}
