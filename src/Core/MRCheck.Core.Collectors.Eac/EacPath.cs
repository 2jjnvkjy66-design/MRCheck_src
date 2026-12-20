using System;

namespace MRCheck.Core.Collectors.Eac;

public sealed record EacPath
{
	public string Path { get; set; } = "";


	public DateTimeOffset? Created { get; set; }

	public DateTimeOffset? Modified { get; set; }
}
