using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using MRCheck.Core.Platform;
using Microsoft.Win32;

namespace MRCheck.Core.Collectors.SteamRegistry;

[SupportedOSPlatform("windows")]
public sealed class SteamRegistryCollector : IArtifactCollector
{
	private const string Base = "Software\\Valve\\Steam";

	public string TaskId => "steam_registry";

	public object Collect(CollectionContext context)
	{
		try
		{
			IReadOnlyDictionary<string, object?> steamValues = RegistryReader.ReadValues(RegistryHive.CurrentUser, "Software\\Valve\\Steam");
			object activeUser = RegistryReader.ReadValue(RegistryHive.CurrentUser, "Software\\Valve\\Steam\\ActiveProcess", "ActiveUser");
			IReadOnlyList<string> userSubKeys = RegistryReader.ReadSubKeyNames(RegistryHive.CurrentUser, "Software\\Valve\\Steam\\Users");
			return SteamRegistryAssembler.Assemble(steamValues, activeUser, userSubKeys);
		}
		catch (Exception ex)
		{
			return new SteamRegistryResult
			{
				Error = ex.Message
			};
		}
	}
}
