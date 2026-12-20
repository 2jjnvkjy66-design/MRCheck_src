using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record GrantStats
{
	public int Total { get; set; }

	public IReadOnlyList<GrantByModerator> ByGranter { get; set; } = new List<GrantByModerator>();


	public IReadOnlyList<GrantByTarget> ByTarget { get; set; } = new List<GrantByTarget>();

}
