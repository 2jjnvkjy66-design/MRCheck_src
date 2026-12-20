using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Runtime.Versioning;
using MRCheck.Contracts;
using Microsoft.Win32;

namespace MRCheck.Core.Collectors.Hwid;

[SupportedOSPlatform("windows")]
public sealed class HwidCollector : IArtifactCollector
{
	private static readonly TimeSpan QueryTimeout = TimeSpan.FromSeconds(5.0);

	private const string CryptoKey = "SOFTWARE\\Microsoft\\Cryptography";

	public string TaskId => "hwid";

	public object Collect(CollectionContext context)
	{
		try
		{
			IReadOnlyList<string> blacklist = MacFilter.Resolve(context.TaskParams);
			List<HwidComponent> list = new List<HwidComponent>();
			int[] failures = new int[1];
			foreach (var item in Wmi.Query("SELECT UUID, Vendor, Name FROM Win32_ComputerSystemProduct", (ManagementBaseObject o) => (uuid: Wmi.Str(o, "UUID"), vendor: Wmi.Str(o, "Vendor"), name: Wmi.Str(o, "Name")), QueryTimeout, Fail))
			{
				list.Add(new HwidComponent
				{
					Kind = "smbios_uuid",
					Value = item.uuid,
					Label = Join(item.vendor, item.name, "Система")
				});
			}
			foreach (var item2 in Wmi.Query("SELECT SerialNumber, Manufacturer, Product FROM Win32_BaseBoard", (ManagementBaseObject o) => (serial: Wmi.Str(o, "SerialNumber"), mfr: Wmi.Str(o, "Manufacturer"), product: Wmi.Str(o, "Product")), QueryTimeout, Fail))
			{
				list.Add(new HwidComponent
				{
					Kind = "baseboard",
					Value = item2.serial,
					Label = Join(item2.mfr, item2.product, "Материнская плата")
				});
			}
			foreach (var item3 in Wmi.Query("SELECT SerialNumber, Model, Size FROM Win32_DiskDrive", (ManagementBaseObject o) => (serial: Wmi.Str(o, "SerialNumber"), model: Wmi.Str(o, "Model"), size: Wmi.Str(o, "Size")), QueryTimeout, Fail))
			{
				list.Add(new HwidComponent
				{
					Kind = "disk",
					Value = item3.serial,
					Label = Join(item3.model, HumanSize(item3.size), "Диск")
				});
			}
			foreach (var item4 in Wmi.Query("SELECT MACAddress, Name, Description FROM Win32_NetworkAdapter WHERE PhysicalAdapter=true", (ManagementBaseObject o) => (mac: Wmi.Str(o, "MACAddress"), name: Wmi.Str(o, "Name"), desc: Wmi.Str(o, "Description")), QueryTimeout, Fail))
			{
				if (!string.IsNullOrWhiteSpace(item4.mac) && !MacFilter.IsVirtual(item4.desc, item4.name, blacklist))
				{
					list.Add(new HwidComponent
					{
						Kind = "mac",
						Value = item4.mac,
						Label = Join(item4.name, null, "Сетевой адаптер")
					});
				}
			}
			foreach (var item5 in Wmi.Query("SELECT PNPDeviceID, Name FROM Win32_VideoController", (ManagementBaseObject o) => (pnp: Wmi.Str(o, "PNPDeviceID"), name: Wmi.Str(o, "Name")), QueryTimeout, Fail))
			{
				if (!string.IsNullOrWhiteSpace(item5.pnp))
				{
					list.Add(new HwidComponent
					{
						Kind = "gpu",
						Value = item5.pnp,
						Label = Join(item5.name, null, "Видеоадаптер")
					});
				}
			}
			foreach (string item6 in Wmi.Query("SELECT Name FROM Win32_Processor", (ManagementBaseObject o) => Wmi.Str(o, "Name"), QueryTimeout, Fail))
			{
				string text = item6?.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(new HwidComponent
					{
						Kind = "cpu_model",
						Value = text,
						Label = text
					});
				}
			}
			string value = ReadMachineGuid(RegistryView.Registry64);
			string machineGuidAlt = ReadMachineGuid(RegistryView.Registry32);
			if (!string.IsNullOrWhiteSpace(value))
			{
				list.Add(new HwidComponent
				{
					Kind = "machine_guid",
					Value = value,
					Label = "Windows MachineGuid"
				});
			}
			IReadOnlyList<MsAccountCandidate> readOnlyList2;
			if (!TaskParamsReader.GetBool(context.TaskParams, "read_identity_accounts"))
			{
				IReadOnlyList<MsAccountCandidate> readOnlyList = Array.Empty<MsAccountCandidate>();
				readOnlyList2 = readOnlyList;
			}
			else
			{
				readOnlyList2 = MsAccountReader.Read(context.CurrentUserSid);
			}
			IReadOnlyList<MsAccountCandidate> msAccounts = readOnlyList2;
			return new HwidReport
			{
				Components = list,
				MachineGuidAlt = machineGuidAlt,
				WmiQueryFailures = failures[0],
				MsAccounts = msAccounts
			};
			void Fail()
			{
				failures[0]++;
			}
		}
		catch (Exception ex)
		{
			return new HwidReport
			{
				Error = ex.Message
			};
		}
	}

	private static string? ReadMachineGuid(RegistryView view)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Cryptography");
			return registryKey2?.GetValue("MachineGuid") as string;
		}
		catch
		{
			return null;
		}
	}

	private static string Join(string? a, string? b, string fallback)
	{
		IEnumerable<string> values = new string[2]
		{
			a?.Trim(),
			b?.Trim()
		}.Where((string x) => !string.IsNullOrEmpty(x));
		string text = string.Join(" ", values);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return fallback;
	}

	private static string? HumanSize(string? sizeBytes)
	{
		if (!long.TryParse(sizeBytes, out var result) || result <= 0)
		{
			return null;
		}
		double num = (double)result / 1000000000.0;
		if (num >= 1000.0)
		{
			return $"{Math.Round(num / 1000.0, 1)}TB";
		}
		return $"{Math.Round(num)}GB";
	}
}
