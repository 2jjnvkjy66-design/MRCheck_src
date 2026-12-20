using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;

namespace MRCheck.Core.Collectors.RecycleBin;

[SupportedOSPlatform("windows")]
public sealed class RecycleBinCollector : IArtifactCollector
{
	public string TaskId => "recycle_bin";

	public object Collect(CollectionContext context)
	{
		string recycleRoot = context.RecycleRoot;
		if (!Directory.Exists(recycleRoot))
		{
			return new RecycleBinResult
			{
				Accessible = false,
				Error = "корзина недоступна"
			};
		}
		List<string> list;
		try
		{
			list = Directory.EnumerateDirectories(recycleRoot).ToList();
		}
		catch (Exception ex)
		{
			return new RecycleBinResult
			{
				Accessible = false,
				Error = "нет доступа: " + ex.Message
			};
		}
		string currentUserSid = context.CurrentUserSid;
		List<RecycleEntry> list2 = new List<RecycleEntry>();
		bool flag = false;
		bool flag2 = false;
		bool otherUsersRestricted = false;
		foreach (string item in list)
		{
			string fileName = Path.GetFileName(item);
			bool flag3 = currentUserSid != null && string.Equals(fileName, currentUserSid, StringComparison.OrdinalIgnoreCase);
			if (flag3)
			{
				flag2 = true;
			}
			List<string> list3;
			try
			{
				list3 = Directory.EnumerateFiles(item).ToList();
			}
			catch (Exception)
			{
				if (!flag3)
				{
					otherUsersRestricted = true;
				}
				continue;
			}
			if (flag3)
			{
				flag = true;
			}
			foreach (string item2 in list3)
			{
				if (Path.GetFileName(item2).StartsWith("$I", StringComparison.Ordinal))
				{
					RecycleEntry recycleEntry = RecycleParser.ParseFile(item2);
					if ((object)recycleEntry != null)
					{
						list2.Add(recycleEntry);
					}
				}
			}
		}
		bool accessible = ((currentUserSid == null) ? (list.Count > 0) : (flag || !flag2));
		return new RecycleBinResult
		{
			Accessible = accessible,
			OtherUsersRestricted = otherUsersRestricted,
			Entries = list2,
			Total = list2.Count
		};
	}
}
