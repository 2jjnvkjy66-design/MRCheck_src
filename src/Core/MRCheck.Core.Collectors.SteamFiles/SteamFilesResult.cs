using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record SteamFilesResult
{
	public string? SteamPath { get; set; }

	public DateTimeOffset? SteamDirCreated { get; set; }

	public Dictionary<string, SteamAccount> Accounts { get; set; } = new Dictionary<string, SteamAccount>();


	public int SsfnCount { get; set; }

	public SteamArtifacts Artifacts { get; set; } = new SteamArtifacts();


	public Dictionary<string, bool> IdentityFilesPresent { get; set; } = new Dictionary<string, bool>();


	public string? Error { get; set; }
}
