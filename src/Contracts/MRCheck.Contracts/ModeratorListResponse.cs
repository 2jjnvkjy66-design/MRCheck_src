using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record ModeratorListResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public IReadOnlyList<ModeratorListItem> Items { get; set; } = new List<ModeratorListItem>();

}
