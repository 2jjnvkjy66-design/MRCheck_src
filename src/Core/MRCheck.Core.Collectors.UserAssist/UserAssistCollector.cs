using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.UserAssist;

[SupportedOSPlatform("windows")]
public sealed class UserAssistCollector : IArtifactCollector
{
	public string TaskId => "userassist";

	public object Collect(CollectionContext context)
	{
		try
		{
			UserAssistRegistryReader.ReadResult readResult = UserAssistRegistryReader.Read();
			if (!readResult.Available)
			{
				return new UserAssistResult
				{
					Available = false,
					Reason = readResult.Reason,
					Error = readResult.Error
				};
			}
			IReadOnlyList<string> stringList = TaskParamsReader.GetStringList(context.TaskParams, "noise_filters");
			return UserAssist.Build(readResult.Rows, stringList, TryGetSelfFileName());
		}
		catch (Exception ex)
		{
			return new UserAssistResult
			{
				Available = false,
				Reason = "Не удалось прочитать UserAssist",
				Error = ex.Message
			};
		}
	}

	private static string? TryGetSelfFileName()
	{
		try
		{
			string processPath = Environment.ProcessPath;
			return (processPath != null) ? Path.GetFileName(processPath) : null;
		}
		catch
		{
			return null;
		}
	}
}
