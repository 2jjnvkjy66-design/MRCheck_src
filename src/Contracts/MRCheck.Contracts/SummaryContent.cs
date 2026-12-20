using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record SummaryContent
{
	public IReadOnlyList<SummaryFile> Files { get; set; } = Array.Empty<SummaryFile>();


	public IReadOnlyList<string> Notes { get; set; } = Array.Empty<string>();

}
