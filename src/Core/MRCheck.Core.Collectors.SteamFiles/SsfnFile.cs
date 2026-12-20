using System;

namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record SsfnFile
{
	public string Name { get; set; } = "";


	public DateTimeOffset? Created { get; set; }

	public DateTimeOffset? Modified { get; set; }
}
