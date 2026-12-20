using System;

namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record LogFile
{
	public string Name { get; set; } = "";


	public DateTimeOffset? Modified { get; set; }

	public long Size { get; set; }
}
