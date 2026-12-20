using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record BanStatusResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public IReadOnlyList<AccountBanSnapshot> Snapshots { get; set; } = Array.Empty<AccountBanSnapshot>();


	public IReadOnlyList<string> Pending { get; set; } = Array.Empty<string>();

}
