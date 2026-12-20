using System;

namespace MRCheck.Core.Native;

public readonly struct DevPropKey
{
	public readonly Guid Fmtid;

	public readonly uint Pid;

	public DevPropKey(Guid fmtid, uint pid)
	{
		Fmtid = fmtid;
		Pid = pid;
	}
}
