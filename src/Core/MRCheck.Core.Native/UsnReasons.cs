using System.Collections.Generic;

namespace MRCheck.Core.Native;

public static class UsnReasons
{
	private static readonly (uint Bit, string Name)[] Names = new(uint, string)[9]
	{
		(1u, "DATA_OVERWRITE"),
		(2u, "DATA_EXTEND"),
		(4u, "DATA_TRUNCATION"),
		(256u, "FILE_CREATE"),
		(512u, "FILE_DELETE"),
		(2048u, "SECURITY_CHANGE"),
		(4096u, "RENAME_OLD_NAME"),
		(8192u, "RENAME_NEW_NAME"),
		(524288u, "CLOSE")
	};

	public static IReadOnlyList<string> Decode(uint reason)
	{
		List<string> list = new List<string>();
		(uint, string)[] names = Names;
		for (int i = 0; i < names.Length; i++)
		{
			var (num, item) = names[i];
			if ((reason & num) != 0)
			{
				list.Add(item);
			}
		}
		if (list.Count <= 0)
		{
			return new List<string> { "0x" + reason.ToString("x") };
		}
		return list;
	}
}
