using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record DigestBinaryVariant
{
	public string? Path { get; set; }

	public string? Sha1 { get; set; }

	public string? Presence { get; set; }

	public IReadOnlyList<string> StrongTags { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> WeakTags { get; set; } = Array.Empty<string>();

}
