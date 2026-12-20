using System.Collections.Generic;

namespace MRCheck.Core.Collectors.SteamRegistry;

public sealed record SteamRegistryResult
{
	public Dictionary<string, List<string>> Accounts { get; set; } = new Dictionary<string, List<string>>();


	public Dictionary<string, object?> Values { get; set; } = new Dictionary<string, object>();


	public string? ActiveUserSteamid64 { get; set; }

	public string? Error { get; set; }
}
