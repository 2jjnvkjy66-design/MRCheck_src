using System;
using System.Collections.Generic;
using System.Linq;

namespace MRCheck.Core.Collectors.Inventory;

public static class InventoryPeripherals
{
	private static readonly string[] GenericNames = new string[22]
	{
		"composite device", "составное", "usb input device", "устройство ввода", "hid-compliant", "hid keyboard", "hid keyboard device", "hid-compliant mouse", "usb audio device", "аудио устройства usb",
		"расширенная клавиатура", "usb hub", "generic usb hub", "root hub", "concentrator", "концентратор", "host controller", "usb human interface", "usb mass storage", "запоминающее устройство",
		"usb-устройство", "usb device"
	};

	public static IReadOnlyList<PeripheralDevice> Build(IEnumerable<RawUsbNode> nodes)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<PeripheralDevice> list = new List<PeripheralDevice>();
		foreach (RawUsbNode node in nodes)
		{
			string value = ((string.IsNullOrEmpty(node.Serial) || node.Serial.Contains('&')) ? "" : node.Serial);
			string item = $"{node.Vid}|{node.Pid}|{value}";
			if (!hashSet.Add(item))
			{
				continue;
			}
			string text = Clean(node.FriendlyName);
			string name;
			if (!string.IsNullOrEmpty(text))
			{
				name = text;
			}
			else
			{
				string text2 = Clean(node.DeviceDesc);
				if (string.IsNullOrEmpty(text2) || IsGeneric(text2))
				{
					continue;
				}
				name = text2;
			}
			string text3 = Clean(node.Mfg);
			if (!string.IsNullOrEmpty(text3) && IsGeneric(text3))
			{
				text3 = null;
			}
			list.Add(new PeripheralDevice
			{
				Name = name,
				Manufacturer = text3
			});
		}
		return list.OrderBy<PeripheralDevice, string>((PeripheralDevice p) => p.Name, StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static string? Clean(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return null;
		}
		int num = raw.LastIndexOf(';');
		string text;
		if (num < 0)
		{
			text = raw;
		}
		else
		{
			int num2 = num + 1;
			text = raw.Substring(num2, raw.Length - num2);
		}
		string text2 = text.Trim();
		if (text2.Length != 0)
		{
			return text2;
		}
		return null;
	}

	private static bool IsGeneric(string name)
	{
		string low = name.ToLowerInvariant();
		return GenericNames.Any((string g) => low.Contains(g));
	}
}
