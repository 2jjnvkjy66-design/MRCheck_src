namespace MRCheck.Contracts;

public sealed record UpdateBanThresholdsRequest
{
	public int SnapshotStalenessHours { get; set; }

	public int SteamBanMaxAgeDays { get; set; }
}
