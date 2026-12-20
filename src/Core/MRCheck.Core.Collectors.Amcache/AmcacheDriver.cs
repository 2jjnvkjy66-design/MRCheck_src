using System;

namespace MRCheck.Core.Collectors.Amcache;

public sealed record AmcacheDriver
{
	public string Name { get; set; } = "";


	public bool KernelMode { get; set; }

	public string? Company { get; set; }

	public string? Version { get; set; }

	public DateTimeOffset? SeenUtc { get; set; }
}
