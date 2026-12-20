using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record ModeratorStatsResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public GrantStats Grants { get; set; } = new GrantStats();


	public IReadOnlyList<ModeratorActivity> Activity { get; set; } = new List<ModeratorActivity>();

}
