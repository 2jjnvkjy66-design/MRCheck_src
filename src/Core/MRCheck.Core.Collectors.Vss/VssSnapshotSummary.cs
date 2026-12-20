using System;

namespace MRCheck.Core.Collectors.Vss;

public sealed record VssSnapshotSummary
{
	public DateTimeOffset? InstallDate { get; set; }

	public string DeviceObject { get; set; } = "";


	public bool ConfigVdfPresent { get; set; }

	public bool LoginUsersPresent { get; set; }

	public int UserdataDirCount { get; set; }

	public int AccountCount { get; set; }

	public string? OpenError { get; set; }
}
