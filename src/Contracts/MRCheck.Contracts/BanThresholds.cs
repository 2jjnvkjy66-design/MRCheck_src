namespace MRCheck.Contracts;

public sealed record BanThresholds
{
	public int SnapshotStalenessHours { get; set; }

	public int SteamBanMaxAgeDays { get; set; }
}
