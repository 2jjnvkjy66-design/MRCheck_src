using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record DigestBinary
{
	public string? Path { get; set; }

	public IReadOnlyList<string> Paths { get; set; } = Array.Empty<string>();


	public string? FileName { get; set; }

	public int? VersionCount { get; set; }

	public DateTimeOffset? VersionEarliest { get; set; }

	public DateTimeOffset? VersionLatest { get; set; }

	public IReadOnlyList<string> Reasons { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> Sources { get; set; } = Array.Empty<string>();


	public int SourceCount { get; set; }

	public string? Publisher { get; set; }

	public string? Presence { get; set; }

	public long? Size { get; set; }

	public DateTimeOffset? BamLastRun { get; set; }

	public int? UserassistRunCount { get; set; }

	public DateTimeOffset? NvidiaGraphicsAt { get; set; }

	public DateTimeOffset? SrumFirstActive { get; set; }

	public DateTimeOffset? SrumLastActive { get; set; }

	public int? SrumActiveDays { get; set; }

	public long? SrumBytesSent { get; set; }

	public long? SrumBytesRecvd { get; set; }

	public string? SignatureState { get; set; }

	public string? SignatureReason { get; set; }

	public string? DownloadHost { get; set; }

	public string Section { get; set; } = "";


	public IReadOnlyList<string> StrongTags { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> WeakTags { get; set; } = Array.Empty<string>();


	public string? Sha1 { get; set; }

	public IReadOnlyList<DigestBinaryVariant> Variants { get; set; } = Array.Empty<DigestBinaryVariant>();

}
