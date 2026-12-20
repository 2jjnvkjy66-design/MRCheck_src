namespace MRCheck.Core.Collectors.Usb;

public readonly record struct UsbTimestamps(byte[]? FirstInstall, byte[]? LastArrival, byte[]? LastRemoval, UsbDateAccess Access);
