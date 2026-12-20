using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.SteamFiles;

public sealed record LoginUsersArtifact
{
	public string? Path { get; set; }

	public bool Exists { get; set; }

	public DateTimeOffset? Created { get; set; }

	public DateTimeOffset? Modified { get; set; }

	public IReadOnlyList<LoginUsersAccount> Accounts { get; set; } = Array.Empty<LoginUsersAccount>();

}
