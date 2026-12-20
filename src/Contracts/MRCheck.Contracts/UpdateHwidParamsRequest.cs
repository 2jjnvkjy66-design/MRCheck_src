using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UpdateHwidParamsRequest
{
	public IReadOnlyDictionary<string, int> Weights { get; set; } = new Dictionary<string, int>();


	public int DiskMaxCount { get; set; }

	public int BoardCap { get; set; }

	public int SameMachineThreshold { get; set; }

	public int ProbablyRelatedThreshold { get; set; }

	public IReadOnlyList<string> MacBlacklist { get; set; } = Array.Empty<string>();


	public int? MinMatchGroups { get; set; }

	public int? MinDisksForLink { get; set; }

	public int? SharedValueMinMachines { get; set; }
}
