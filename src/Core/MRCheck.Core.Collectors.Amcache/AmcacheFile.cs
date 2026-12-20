using System;
using MRCheck.Core.Signing;

namespace MRCheck.Core.Collectors.Amcache;

public sealed record AmcacheFile
{
	public string Path { get; set; } = "";


	public string FileName { get; set; } = "";


	public string? Sha1 { get; set; }

	public long Size { get; set; }

	public string? Publisher { get; set; }

	public string? ProductName { get; set; }

	public string? BinaryType { get; set; }

	public DateTimeOffset? SeenUtc { get; set; }

	public string? LinkDateRaw { get; set; }

	public bool OnSystemDrive { get; set; }

	public string Presence { get; set; } = "present";


	public string? GroupKey { get; set; }

	public bool Hidden { get; set; }

	public string? HiddenReason { get; set; }

	public bool IsSelf { get; set; }

	public SignatureInfo? Signature { get; set; }
}
