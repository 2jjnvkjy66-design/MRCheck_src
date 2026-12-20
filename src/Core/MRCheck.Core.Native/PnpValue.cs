namespace MRCheck.Core.Native;

public readonly record struct PnpValue(byte[]? Bytes, PnpStatus Status);
