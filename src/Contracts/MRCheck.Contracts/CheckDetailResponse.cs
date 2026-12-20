using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record CheckDetailResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public string Id { get; set; } = "";


	public string Steamid { get; set; } = "";


	public DateTimeOffset CreatedAt { get; set; }

	public Moderator Moderator { get; set; } = new Moderator();


	public ReportMeta? Meta { get; set; }

	public string? ToolVersion { get; set; }

	public bool VersionOutdated { get; set; }

	public IReadOnlyList<RelatedCheck> RelatedChecks { get; set; } = Array.Empty<RelatedCheck>();


	public bool RelatedUncomparable { get; set; }

	public IReadOnlyList<MsAccountMatch> RelatedByMsAccount { get; set; } = Array.Empty<MsAccountMatch>();


	public IReadOnlyList<MailIdentityLink> MailIdentities { get; set; } = Array.Empty<MailIdentityLink>();


	public CheckDiscord? Discord { get; set; }

	public IReadOnlyList<DiscordMatch> RelatedByDiscord { get; set; } = Array.Empty<DiscordMatch>();


	public Coverage Coverage { get; set; } = new Coverage();


	public ReportDigest? Digest { get; set; }

	public IReadOnlyList<FoundAccount> Accounts { get; set; } = Array.Empty<FoundAccount>();


	public IReadOnlyList<UserdataFolderFact> UserdataFolders { get; set; } = Array.Empty<UserdataFolderFact>();


	public IReadOnlyList<AccountBanSnapshot> AccountBans { get; set; } = Array.Empty<AccountBanSnapshot>();


	public Dictionary<string, object>? Collected { get; set; }

	public UsbDevicesReport? UsbDevices { get; set; }

	public DateTimeOffset? RawPurgedAt { get; set; }

	public RetentionHoldInfo? RetentionHold { get; set; }
}
