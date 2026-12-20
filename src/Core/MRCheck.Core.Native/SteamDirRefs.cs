using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace MRCheck.Core.Native;

public sealed record SteamDirRefs
{
	public IReadOnlySet<ulong> Dirs { get; set; } = new HashSet<ulong>();


	public ulong? Userdata { get; set; }

	public bool Resolved => Dirs.Count > 0;

	public static readonly SteamDirRefs None = new SteamDirRefs();

	[CompilerGenerated]
	private SteamDirRefs(SteamDirRefs original)
	{
		Dirs = original.Dirs;
		Userdata = original.Userdata;
	}

	public SteamDirRefs()
	{
	}
}
