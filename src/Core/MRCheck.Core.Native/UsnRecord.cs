using System;
using System.Collections.Generic;

namespace MRCheck.Core.Native;

public sealed record UsnRecord
{
	public long Usn { get; set; }

	public string FileName { get; set; } = "";


	public uint Reason { get; set; }

	public IReadOnlyList<string> Reasons { get; set; } = Array.Empty<string>();


	public DateTimeOffset? Timestamp { get; set; }

	public ulong FileRef { get; set; }

	public ulong ParentRef { get; set; }

	public uint Attributes { get; set; }
}
