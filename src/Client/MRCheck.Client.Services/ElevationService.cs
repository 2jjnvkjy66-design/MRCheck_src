using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Versioning;
using System.Security.Principal;

namespace MRCheck.Client.Services;

[SupportedOSPlatform("windows")]
public sealed class ElevationService : IElevationService
{
	public bool IsAdministrator()
	{
		using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
		return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
	}

	public bool TryRelaunchAsAdministrator()
	{
		string processPath = Environment.ProcessPath;
		if (string.IsNullOrEmpty(processPath))
		{
			return false;
		}
		ProcessStartInfo startInfo = new ProcessStartInfo
		{
			FileName = processPath,
			UseShellExecute = true,
			Verb = "runas"
		};
		try
		{
			return Process.Start(startInfo) != null;
		}
		catch (Win32Exception)
		{
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
