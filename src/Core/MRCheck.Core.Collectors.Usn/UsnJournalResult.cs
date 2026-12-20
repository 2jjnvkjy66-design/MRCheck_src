using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Usn;

public sealed record UsnJournalResult
{
	public bool Available { get; set; }

	public UsnJournalInfo? Journal { get; set; }

	public IReadOnlyList<UsnEvent> Deletions { get; set; } = Array.Empty<UsnEvent>();


	public IReadOnlyList<UsnEvent> Creations { get; set; } = Array.Empty<UsnEvent>();


	public IReadOnlyList<UsnDeletedAccountDir> DeletedAccountDirs { get; set; } = Array.Empty<UsnDeletedAccountDir>();


	public int DeletionCount { get; set; }

	public int CreationCount { get; set; }

	public int FilteredNoiseCount { get; set; }

	public bool SteamDirsResolved { get; set; }

	public int DroppedOutsideSteam { get; set; }

	public string? Error { get; set; }
}
