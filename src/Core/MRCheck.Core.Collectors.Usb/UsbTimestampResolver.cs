using System;
using System.Linq;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.Usb;

public static class UsbTimestampResolver
{
	public static UsbTimestamps Resolve(Func<DevPropKey, PnpValue> pnp, Func<string, PnpValue> registry)
	{
		(byte[], UsbDateAccess) tuple = ResolveField(pnp, registry, new DevPropKey[2]
		{
			PnpDeviceProperties.FirstInstallDate,
			PnpDeviceProperties.InstallDate
		}, "0064");
		(byte[], UsbDateAccess) tuple2 = ResolveField(pnp, registry, new DevPropKey[1] { PnpDeviceProperties.LastArrivalDate }, "0066");
		(byte[], UsbDateAccess) tuple3 = ResolveField(pnp, registry, new DevPropKey[1] { PnpDeviceProperties.LastRemovalDate }, "0067");
		UsbDateAccess access = Aggregate(tuple.Item2, tuple2.Item2, tuple3.Item2);
		return new UsbTimestamps(tuple.Item1, tuple2.Item1, tuple3.Item1, access);
	}

	private static (byte[]? Bytes, UsbDateAccess Access) ResolveField(Func<DevPropKey, PnpValue> pnp, Func<string, PnpValue> registry, DevPropKey[] pnpKeys, string registryPid)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (DevPropKey arg in pnpKeys)
		{
			PnpValue pnpValue = pnp(arg);
			switch (pnpValue.Status)
			{
			case PnpStatus.Ok:
				if (pnpValue.Bytes != null)
				{
					return (Bytes: pnpValue.Bytes, Access: UsbDateAccess.Ok);
				}
				break;
			case PnpStatus.DeviceAbsent:
				flag = true;
				break;
			case PnpStatus.AccessDenied:
				flag2 = true;
				break;
			}
			if (flag)
			{
				break;
			}
		}
		PnpValue pnpValue2 = registry(registryPid);
		if (pnpValue2.Status == PnpStatus.Ok && pnpValue2.Bytes != null)
		{
			return (Bytes: pnpValue2.Bytes, Access: UsbDateAccess.Ok);
		}
		if (pnpValue2.Status == PnpStatus.AccessDenied || flag2)
		{
			return (Bytes: null, Access: UsbDateAccess.AccessDenied);
		}
		if (flag)
		{
			return (Bytes: null, Access: UsbDateAccess.DeviceAbsent);
		}
		return (Bytes: null, Access: UsbDateAccess.Ok);
	}

	private static UsbDateAccess Aggregate(params UsbDateAccess[] parts)
	{
		if (parts.Contains(UsbDateAccess.AccessDenied))
		{
			return UsbDateAccess.AccessDenied;
		}
		if (parts.Contains(UsbDateAccess.DeviceAbsent))
		{
			return UsbDateAccess.DeviceAbsent;
		}
		return UsbDateAccess.Ok;
	}
}
