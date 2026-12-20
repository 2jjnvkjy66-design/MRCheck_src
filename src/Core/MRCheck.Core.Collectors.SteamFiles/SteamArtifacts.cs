using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record SteamArtifacts
{
	public LoginUsersArtifact Loginusers { get; set; } = new LoginUsersArtifact();


	public ConfigVdfArtifact ConfigVdf { get; set; } = new ConfigVdfArtifact();


	public IReadOnlyList<SsfnFile> SsfnFiles { get; set; } = Array.Empty<SsfnFile>();


	public UserdataArtifact Userdata { get; set; } = new UserdataArtifact();


	public LogsArtifact Logs { get; set; } = new LogsArtifact();

}
