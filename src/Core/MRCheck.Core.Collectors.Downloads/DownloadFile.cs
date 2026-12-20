using System;
using MRCheck.Core.Signing;

namespace MRCheck.Core.Collectors.Downloads;

public sealed record DownloadFile
{
	public string Name { get; set; } = "";


	public DateTimeOffset? ModifiedAt { get; set; }

	public long Size { get; set; }

	public ZoneInfo? Zone { get; set; }

	public SignatureInfo? Signature { get; set; }
}
