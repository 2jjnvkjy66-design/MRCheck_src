using System;

namespace MRCheck.Contracts;

public sealed record ModeratorListItem
{
	public string Id { get; set; } = "";


	public string? Steamid64 { get; set; }

	public string Name { get; set; } = "";


	public string Role { get; set; } = "";


	public bool IsOwner { get; set; }

	public bool IsActive { get; set; }

	public Moderator? GrantedBy { get; set; }

	public DateTimeOffset? GrantedAt { get; set; }

	public DateTimeOffset CreatedAt { get; set; }

	public DateTimeOffset? LastLoginAt { get; set; }

	public bool IsSelf { get; set; }
}
