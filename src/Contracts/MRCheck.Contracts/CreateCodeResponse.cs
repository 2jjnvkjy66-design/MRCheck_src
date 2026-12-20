using System;

namespace MRCheck.Contracts;

public sealed record CreateCodeResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public string Code { get; set; } = "";


	public string Steamid { get; set; } = "";


	public DateTimeOffset CreatedAt { get; set; }

	public DateTimeOffset ExpiresAt { get; set; }

	public int TtlSeconds { get; set; }

	public bool Used { get; set; }

	public Moderator CreatedBy { get; set; } = new Moderator();

}
