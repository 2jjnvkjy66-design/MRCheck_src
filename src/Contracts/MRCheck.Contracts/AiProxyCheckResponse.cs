using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record AiProxyCheckResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public bool ProxyConfigured { get; set; }

	public IReadOnlyList<AiProxyCheckItem> Items { get; set; } = Array.Empty<AiProxyCheckItem>();

}
