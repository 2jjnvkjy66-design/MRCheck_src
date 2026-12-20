using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Vss;

public sealed record VssSnapshotInput
{
	public DateTimeOffset? InstallDate { get; set; }

	public string DeviceObject { get; set; } = "";


	public IReadOnlyList<VssArtifactHit> Hits { get; set; } = Array.Empty<VssArtifactHit>();


	public bool ConfigVdfPresent { get; set; }

	public bool LoginUsersPresent { get; set; }

	public int UserdataDirCount { get; set; }

	public string? OpenError { get; set; }

	public IReadOnlyList<VssUserdataNoStructure> UserdataNoStructure { get; set; } = Array.Empty<VssUserdataNoStructure>();

}
