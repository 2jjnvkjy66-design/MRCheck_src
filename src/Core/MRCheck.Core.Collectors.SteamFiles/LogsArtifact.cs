using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record LogsArtifact
{
	public string? Path { get; set; }

	public bool Exists { get; set; }

	public IReadOnlyList<LogFile> Files { get; set; } = Array.Empty<LogFile>();

}
