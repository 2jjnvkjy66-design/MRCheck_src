using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using System.Security.Principal;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.Bam;

[SupportedOSPlatform("windows")]
public sealed class BamCollector : IArtifactCollector
{
	public string TaskId => "bam";

	public object Collect(CollectionContext context)
	{
		try
		{
			if (!IsElevated())
			{
				return new BamResult
				{
					Available = false,
					Reason = "Нет прав администратора (требуется UAC)"
				};
			}
			BamRegistryReader.ReadResult readResult = BamRegistryReader.Read();
			if (!readResult.Available)
			{
				return new BamResult
				{
					Available = false,
					Reason = readResult.Reason,
					Error = readResult.Error
				};
			}
			IReadOnlyList<string> stringList = TaskParamsReader.GetStringList(context.TaskParams, "noise_filters");
			return Bam.Build(readResult.Rows, TryGetCurrentSid(), stringList, TryGetSelfFileName(), DosDeviceMap.Build(), readResult.DamPresent);
		}
		catch (Exception ex)
		{
			return new BamResult
			{
				Available = false,
				Reason = "Не удалось прочитать BAM/DAM",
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
