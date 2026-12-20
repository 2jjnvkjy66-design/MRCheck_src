using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using System.Security.Principal;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.Srum;

[SupportedOSPlatform("windows")]
public sealed class SrumCollector : IArtifactCollector
{
	public string TaskId => "srum";

	public object Collect(CollectionContext context)
	{
		try
		{
			if (!IsElevated())
			{
				return new SrumResult
				{
					Available = false,
					Reason = "Нет прав администратора (требуется UAC)"
				};
			}
			SrumReadResult srumReadResult = SrumEseReader.Read();
			if (!srumReadResult.Available)
			{
				return new SrumResult
				{
					Available = false,
					Reason = srumReadResult.Reason,
					Error = srumReadResult.Error
				};
			}
			IReadOnlyList<string> stringList = TaskParamsReader.GetStringList(context.TaskParams, "noise_filters");
			return Srum.Build(srumReadResult.Rows, TryGetCurrentSid(), stringList, TryGetSelfFileName(), srumReadResult.DeviceMap);
		}
		catch (Exception ex)
		{
			return new SrumResult
			{
				Available = false,
				Reason = "Не удалось прочитать SRUM",
				Error = ex.Message
			};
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

	private static string? TryGetCurrentSid()
	{
		try
		{
			using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
			return windowsIdentity.User?.Value;
		}
		catch
		{
			return null;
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
