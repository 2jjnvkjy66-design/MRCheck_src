using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record ModeratorCodesResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public IReadOnlyList<ModeratorCodeItem> Items { get; set; } = new List<ModeratorCodeItem>();


	public string? NextCursor { get; set; }
}
