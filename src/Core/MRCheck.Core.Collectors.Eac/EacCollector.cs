using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using MRCheck.Core.Platform;

namespace MRCheck.Core.Collectors.Eac;

[SupportedOSPlatform("windows")]
public sealed class EacCollector : IArtifactCollector
{
	public string TaskId => "eac";

	public object Collect(CollectionContext context)
	{
		try
		{
			string[] obj = new string[3]
			{
				"C:\\Program Files (x86)\\EasyAntiCheat",
				Path.Combine(context.HomeDir, "AppData", "Local", "EasyAntiCheat"),
				Path.Combine(context.HomeDir, "AppData", "Roaming", "EasyAntiCheat")
			};
			List<EacPath> list = new List<EacPath>();
			string[] array = obj;
			foreach (string path in array)
			{
				if (Directory.Exists(path))
				{
					Timestamps timestamps = FileTimestamps.Of(path);
					list.Add(new EacPath
					{
						Path = path,
						Created = timestamps.Created,
						Modified = timestamps.Modified
					});
				}
			}
			return new EacResult
			{
				Paths = list
			};
		}
		catch (Exception ex)
		{
			return new EacResult
			{
				Error = ex.Message
			};
		}
	}
}
