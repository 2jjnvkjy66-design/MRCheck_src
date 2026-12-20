using System;

namespace MRCheck.Core.Collectors.Srum;

public sealed record SrumRawRow(string AppPath, string UserSid, DateTime TimestampUtc, bool IsNetwork, long BytesSent, long BytesRecvd);
