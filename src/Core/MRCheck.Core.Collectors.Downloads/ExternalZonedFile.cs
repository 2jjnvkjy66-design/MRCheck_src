using System;

namespace MRCheck.Core.Collectors.Downloads;

public sealed record ExternalZonedFile
{
	public string Path { get; set; } = "";


	public DateTimeOffset? ModifiedAt { get; set; }

	public ZoneInfo Zone { get; set; } = new ZoneInfo();

}
