using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record UserdataArtifact
{
	public string? Path { get; set; }

	public bool Exists { get; set; }

	public IReadOnlyList<UserdataEntry> Entries { get; set; } = Array.Empty<UserdataEntry>();

}
