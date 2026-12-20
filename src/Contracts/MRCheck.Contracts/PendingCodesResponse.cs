using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record PendingCodesResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public IReadOnlyList<PendingCode> Items { get; set; } = Array.Empty<PendingCode>();

}
