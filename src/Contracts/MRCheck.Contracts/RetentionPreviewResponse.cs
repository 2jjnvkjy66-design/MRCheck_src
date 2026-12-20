using System;

namespace MRCheck.Contracts;

public sealed record RetentionPreviewResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public bool Enabled { get; set; }

	public bool DryRun { get; set; }

	public int Days { get; set; }

	public DateTimeOffset Cutoff { get; set; }

	public int EligibleCount { get; set; }

	public int HeldCount { get; set; }

	public int AlreadyPurgedCount { get; set; }

	public DateTimeOffset? OldestReceivedAt { get; set; }

	public long? ApproxBytesToFree { get; set; }
}
