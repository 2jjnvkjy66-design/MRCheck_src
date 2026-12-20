using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record DigestPublisherGroup
{
	public string Publisher { get; set; } = "";


	public int Count { get; set; }

	public IReadOnlyList<DigestBinary> Files { get; set; } = Array.Empty<DigestBinary>();


	public string Section { get; set; } = "amcache";

}
