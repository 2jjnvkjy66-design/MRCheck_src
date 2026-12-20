using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Hwid;

public static class MacFilter
{
	public static readonly IReadOnlyList<string> DefaultBlacklist = new string[12]
	{
		"hyper-v", "virtual", "vmware", "virtualbox", "vbox", "tap", "tun", "vpn", "loopback", "pseudo",
		"wan miniport", "bluetooth"
	};

	public static IReadOnlyList<string> Resolve(IReadOnlyDictionary<string, object?>? taskParams)
	{
		IReadOnlyList<string> stringList = TaskParamsReader.GetStringList(taskParams, "mac_blacklist");
		if (stringList == null || stringList.Count <= 0)
		{
			return DefaultBlacklist;
		}
		return stringList;
	}

	public static bool IsVirtual(string? description, string? name, IReadOnlyList<string> blacklist)
	{
		string text = (description + " " + name).ToLowerInvariant();
		foreach (string item in blacklist)
		{
			if (!string.IsNullOrEmpty(item) && text.Contains(item.ToLowerInvariant()))
			{
				return true;
			}
		}
		return false;
	}
}
