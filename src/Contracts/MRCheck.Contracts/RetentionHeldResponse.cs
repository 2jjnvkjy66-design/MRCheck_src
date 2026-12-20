using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record RetentionHeldResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public IReadOnlyList<RetentionHeldItem> Items { get; set; } = Array.Empty<RetentionHeldItem>();

}
