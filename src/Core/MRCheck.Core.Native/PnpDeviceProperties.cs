using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class PnpDeviceProperties
{
	private static readonly Guid TimestampsFmtid = new Guid("83da6326-97a6-4088-9453-a1923f573b29");

	public static readonly DevPropKey InstallDate = new DevPropKey(TimestampsFmtid, 100u);

	public static readonly DevPropKey FirstInstallDate = new DevPropKey(TimestampsFmtid, 101u);

	public static readonly DevPropKey LastArrivalDate = new DevPropKey(TimestampsFmtid, 102u);

	public static readonly DevPropKey LastRemovalDate = new DevPropKey(TimestampsFmtid, 103u);

	private const uint DEVPROP_TYPE_FILETIME = 16u;

	private const uint CM_LOCATE_DEVNODE_NORMAL = 0u;

	private const uint CM_LOCATE_DEVNODE_PHANTOM = 1u;

	private const int CR_SUCCESS = 0;

	private const int CR_BUFFER_SMALL = 26;

	private const int CR_NO_SUCH_VALUE = 37;

	public static PnpValue GetFileTime(string instanceId, in DevPropKey key)
	{
		if (!TryLocate(instanceId, out var devInst))
		{
			return new PnpValue(null, PnpStatus.DeviceAbsent);
		}
		uint propertyBufferSize = 0u;
		uint propertyType;
		switch (CM_Get_DevNode_PropertyW(devInst, in key, out propertyType, null, ref propertyBufferSize, 0u))
		{
		case 37:
			return new PnpValue(null, PnpStatus.Missing);
		case 26:
			if (propertyBufferSize != 0)
			{
				byte[] array = new byte[propertyBufferSize];
				if (CM_Get_DevNode_PropertyW(devInst, in key, out var propertyType2, array, ref propertyBufferSize, 0u) != 0 || propertyType2 != 16)
				{
					return new PnpValue(null, PnpStatus.Missing);
				}
				return new PnpValue(array, PnpStatus.Ok);
			}
			goto default;
		default:
			return new PnpValue(null, PnpStatus.Missing);
		}
	}

	private static bool TryLocate(string instanceId, out uint devInst)
	{
		if (CM_Locate_DevNodeW(out devInst, instanceId, 0u) == 0)
		{
			return true;
		}
		if (CM_Locate_DevNodeW(out devInst, instanceId, 1u) == 0)
		{
			return true;
		}
		devInst = 0u;
		return false;
	}

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
	private static extern int CM_Locate_DevNodeW(out uint pdnDevInst, string pDeviceID, uint ulFlags);

	[DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
	private static extern int CM_Get_DevNode_PropertyW(uint dnDevInst, in DevPropKey propertyKey, out uint propertyType, byte[]? propertyBuffer, ref uint propertyBufferSize, uint ulFlags);
}
