using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record MyChecksResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public DateTimeOffset From { get; set; }

	public DateTimeOffset To { get; set; }

	public Moderator? Moderator { get; set; }

	public MyChecksStats Stats { get; set; } = new MyChecksStats();


	public IReadOnlyList<MyCheckItem> Items { get; set; } = Array.Empty<MyCheckItem>();


	public IReadOnlyList<TeamMemberSummary>? Team { get; set; }
}
