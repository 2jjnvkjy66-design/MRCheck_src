using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Principal;
using MRCheck.Contracts;
using MRCheck.Core.Native;
using Microsoft.Win32;

namespace MRCheck.Core.Collectors.Usb;

[SupportedOSPlatform("windows")]
public sealed class UsbHistoryCollector : IArtifactCollector
{
	private const string UsbstorPath = "SYSTEM\\CurrentControlSet\\Enum\\USBSTOR";

	private const string UsbPath = "SYSTEM\\CurrentControlSet\\Enum\\USB";

	private const string TimestampsGuid = "{83da6326-97a6-4088-9453-a1923f573b29}";

	public string TaskId => "usb_history";

	public object Collect(CollectionContext context)
	{
		if (!IsElevated())
		{
			return new UsbHistoryResult
			{
				Accessible = false,
				Reason = "Нет прав администратора"
			};
		}
		try
		{
			List<UsbDeviceRaw> list = new List<UsbDeviceRaw>();
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Default);
			List<UsbDeviceFacts> usbDevices = CollectUsbDevices(registryKey);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\USBSTOR");
			if (registryKey2 == null)
			{
				return UsbHistory.Build(list, ReadBootTime())with
				{
					UsbDevices = usbDevices
				};
			}
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				using RegistryKey registryKey3 = registryKey2.OpenSubKey(text);
				if (registryKey3 == null)
				{
					continue;
				}
				string[] subKeyNames2 = registryKey3.GetSubKeyNames();
				foreach (string text2 in subKeyNames2)
				{
					RegistryKey instance = registryKey3.OpenSubKey(text2);
					try
					{
						if (instance != null)
						{
							string instanceId = "USBSTOR\\" + text + "\\" + text2;
							UsbTimestamps usbTimestamps = UsbTimestampResolver.Resolve((DevPropKey key) => PnpDeviceProperties.GetFileTime(instanceId, in key), (string pid) => ReadRegistryTimestamp(instance, pid));
							list.Add(new UsbDeviceRaw
							{
								ClassKey = text,
								InstanceId = instanceId,
								FriendlyName = (instance.GetValue("FriendlyName") as string),
								FirstInstall = usbTimestamps.FirstInstall,
								LastArrival = usbTimestamps.LastArrival,
								LastRemoval = usbTimestamps.LastRemoval,
								Access = usbTimestamps.Access
							});
						}
					}
					finally
					{
						if (instance != null)
						{
							((IDisposable)instance).Dispose();
						}
					}
				}
			}
			return UsbHistory.Build(list, ReadBootTime())with
			{
				UsbDevices = usbDevices
			};
		}
		catch (Exception ex)
		{
			return new UsbHistoryResult
			{
				Accessible = false,
				Reason = "Ошибка чтения USBSTOR",
				Error = ex.Message
			};
		}
	}

	private static List<UsbDeviceFacts> CollectUsbDevices(RegistryKey baseKey)
	{
		List<UsbDeviceFacts> list = new List<UsbDeviceFacts>();
		try
		{
			using RegistryKey registryKey = baseKey.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\USB");
			if (registryKey == null)
			{
				return list;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				var (text2, text3) = ParseVidPid(text);
				using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
				if (registryKey2 == null)
				{
					continue;
				}
				string[] subKeyNames2 = registryKey2.GetSubKeyNames();
				foreach (string text4 in subKeyNames2)
				{
					using RegistryKey registryKey3 = registryKey2.OpenSubKey(text4);
					if (registryKey3 != null)
					{
						bool hasOwnSerial = !string.IsNullOrEmpty(text4) && !text4.Contains('&');
						var (firstConnect, lastConnect, lastRemoval) = ReadDeviceTimestamps("USB\\" + text + "\\" + text4);
						list.Add(new UsbDeviceFacts
						{
							Vid = (text2 ?? ""),
							Pid = (text3 ?? ""),
							ClassGuid = (registryKey3.GetValue("ClassGUID") as string),
							Service = (registryKey3.GetValue("Service") as string),
							ContainerId = (registryKey3.GetValue("ContainerID") as string),
							HasOwnSerial = hasOwnSerial,
							CompatibleIds = AsStrings(registryKey3.GetValue("CompatibleIDs")),
							HardwareIds = AsStrings(registryKey3.GetValue("HardwareID")),
							DeviceDesc = (registryKey3.GetValue("DeviceDesc") as string),
							FriendlyName = (registryKey3.GetValue("FriendlyName") as string),
							Mfg = (registryKey3.GetValue("Mfg") as string),
							FirstConnect = firstConnect,
							LastConnect = lastConnect,
							LastRemoval = lastRemoval
						});
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static (DateTimeOffset? First, DateTimeOffset? Last, DateTimeOffset? Removal) ReadDeviceTimestamps(string instanceId)
	{
		string instanceId2 = instanceId;
		UsbTimestamps usbTimestamps = UsbTimestampResolver.Resolve((DevPropKey key) => PnpDeviceProperties.GetFileTime(instanceId2, in key), (string _) => new PnpValue(null, PnpStatus.Missing));
		return (First: UsbHistory.FromFileTime(usbTimestamps.FirstInstall), Last: UsbHistory.FromFileTime(usbTimestamps.LastArrival), Removal: UsbHistory.FromFileTime(usbTimestamps.LastRemoval));
	}

	private static (string? Vid, string? Pid) ParseVidPid(string key)
	{
		string item = null;
		string item2 = null;
		string[] array = key.Split('&');
		foreach (string text in array)
		{
			if (text.StartsWith("VID_", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = text;
				item = text2.Substring(4, text2.Length - 4);
			}
			else if (text.StartsWith("PID_", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = text;
				item2 = text2.Substring(4, text2.Length - 4);
			}
		}
		return (Vid: item, Pid: item2);
	}

	private static IReadOnlyList<string> AsStrings(object? value)
	{
		if (!(value is string[] source))
		{
			return Array.Empty<string>();
		}
		return source.Where((string s) => !string.IsNullOrEmpty(s)).ToArray();
	}

	private static PnpValue ReadRegistryTimestamp(RegistryKey instance, string pid)
	{
		try
		{
			using RegistryKey registryKey = instance.OpenSubKey("Properties\\{83da6326-97a6-4088-9453-a1923f573b29}\\" + pid);
			byte[] obj = registryKey?.GetValue(null) as byte[];
			return new PnpValue(obj, (obj == null) ? PnpStatus.Missing : PnpStatus.Ok);
		}
		catch (SecurityException)
		{
			return new PnpValue(null, PnpStatus.AccessDenied);
		}
		catch
		{
			return new PnpValue(null, PnpStatus.Missing);
		}
	}

	private static bool IsElevated()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	private static DateTimeOffset? ReadBootTime()
	{
		try
		{
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(new ManagementScope("\\\\.\\root\\cimv2"), new ObjectQuery("SELECT LastBootUpTime FROM Win32_OperatingSystem"));
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				using (item)
				{
					string text = item["LastBootUpTime"]?.ToString();
					if (string.IsNullOrEmpty(text))
					{
						continue;
					}
					return new DateTimeOffset(ManagementDateTimeConverter.ToDateTime(text).ToUniversalTime(), TimeSpan.Zero);
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
