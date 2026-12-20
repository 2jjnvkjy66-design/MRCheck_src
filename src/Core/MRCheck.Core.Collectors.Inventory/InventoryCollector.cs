using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Runtime.Versioning;
using MRCheck.Core.Collectors.Hwid;
using Microsoft.Win32;

namespace MRCheck.Core.Collectors.Inventory;

[SupportedOSPlatform("windows")]
public sealed class InventoryCollector : IArtifactCollector
{
	private static readonly TimeSpan QueryTimeout = TimeSpan.FromSeconds(5.0);

	public string TaskId => "inventory";

	public object Collect(CollectionContext context)
	{
		try
		{
			int[] failures = new int[1];
			CpuInfo cpu = Wmi.Query("SELECT Name, NumberOfCores, NumberOfLogicalProcessors FROM Win32_Processor", (ManagementBaseObject o) => new CpuInfo
			{
				Name = Wmi.Str(o, "Name")?.Trim(),
				Cores = Int(Wmi.Str(o, "NumberOfCores")),
				LogicalProcessors = Int(Wmi.Str(o, "NumberOfLogicalProcessors"))
			}, QueryTimeout, Fail).FirstOrDefault();
			IReadOnlyList<MemoryModule> readOnlyList = Wmi.Query("SELECT Capacity, Speed, Manufacturer, PartNumber FROM Win32_PhysicalMemory", (ManagementBaseObject o) => new MemoryModule
			{
				CapacityBytes = Long(Wmi.Str(o, "Capacity")),
				SpeedMhz = Int(Wmi.Str(o, "Speed")),
				Manufacturer = Wmi.Str(o, "Manufacturer")?.Trim(),
				PartNumber = Wmi.Str(o, "PartNumber")?.Trim()
			}, QueryTimeout, Fail);
			long? memoryTotalBytes = (readOnlyList.Any((MemoryModule m) => m.CapacityBytes.HasValue) ? new long?(readOnlyList.Sum((MemoryModule m) => m.CapacityBytes.GetValueOrDefault())) : null);
			BaseboardInfo baseboard = Wmi.Query("SELECT Manufacturer, Product FROM Win32_BaseBoard", (ManagementBaseObject o) => new BaseboardInfo
			{
				Manufacturer = Wmi.Str(o, "Manufacturer")?.Trim(),
				Product = Wmi.Str(o, "Product")?.Trim()
			}, QueryTimeout, Fail).FirstOrDefault();
			IReadOnlyList<DiskInfo> disks = Wmi.Query("SELECT Model, Size, MediaType, InterfaceType FROM Win32_DiskDrive", (ManagementBaseObject o) => new DiskInfo
			{
				Model = Wmi.Str(o, "Model")?.Trim(),
				SizeBytes = Long(Wmi.Str(o, "Size")),
				MediaType = Wmi.Str(o, "MediaType")?.Trim(),
				InterfaceType = Wmi.Str(o, "InterfaceType")?.Trim()
			}, QueryTimeout, Fail);
			IReadOnlyList<GpuInfo> gpus = Wmi.Query("SELECT Name, AdapterRAM, DriverVersion FROM Win32_VideoController", (ManagementBaseObject o) => new GpuInfo
			{
				Name = Wmi.Str(o, "Name")?.Trim(),
				AdapterRamBytes = Long(Wmi.Str(o, "AdapterRAM")),
				DriverVersion = Wmi.Str(o, "DriverVersion")?.Trim()
			}, QueryTimeout, Fail);
			IReadOnlyList<NetworkAdapterInfo> networkAdapters = Wmi.Query("SELECT Name, Description FROM Win32_NetworkAdapter WHERE PhysicalAdapter=true", (ManagementBaseObject o) => new NetworkAdapterInfo
			{
				Name = Wmi.Str(o, "Name")?.Trim(),
				Description = Wmi.Str(o, "Description")?.Trim()
			}, QueryTimeout, Fail);
			IReadOnlyList<PeripheralDevice> peripherals = CollectPeripherals(Fail);
			return new InventoryResult
			{
				Cpu = cpu,
				Memory = readOnlyList,
				MemoryTotalBytes = memoryTotalBytes,
				Baseboard = baseboard,
				Disks = disks,
				Gpus = gpus,
				NetworkAdapters = networkAdapters,
				Peripherals = peripherals,
				WmiQueryFailures = failures[0]
			};
			void Fail()
			{
				failures[0]++;
			}
		}
		catch (Exception ex)
		{
			return new InventoryResult
			{
				Error = ex.Message
			};
		}
	}

	private static IReadOnlyList<PeripheralDevice> CollectPeripherals(Action onFailure)
	{
		try
		{
			List<RawUsbNode> list = new List<RawUsbNode>();
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Default);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\USB");
			if (registryKey2 == null)
			{
				return Array.Empty<PeripheralDevice>();
			}
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				var (vid, pid) = ParseVidPid(text);
				using RegistryKey registryKey3 = registryKey2.OpenSubKey(text);
				if (registryKey3 == null)
				{
					continue;
				}
				string[] subKeyNames2 = registryKey3.GetSubKeyNames();
				foreach (string text2 in subKeyNames2)
				{
					using RegistryKey registryKey4 = registryKey3.OpenSubKey(text2);
					if (registryKey4 != null)
					{
						list.Add(new RawUsbNode
						{
							Vid = vid,
							Pid = pid,
							Serial = text2,
							FriendlyName = (registryKey4.GetValue("FriendlyName") as string),
							DeviceDesc = (registryKey4.GetValue("DeviceDesc") as string),
							Mfg = (registryKey4.GetValue("Mfg") as string)
						});
					}
				}
			}
			return InventoryPeripherals.Build(list);
		}
		catch
		{
			onFailure();
			return Array.Empty<PeripheralDevice>();
		}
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

	private static int? Int(string? s)
	{
		if (!int.TryParse(s, out var result))
		{
			return null;
		}
		return result;
	}

	private static long? Long(string? s)
	{
		if (!long.TryParse(s, out var result))
		{
			return null;
		}
		return result;
	}
}
