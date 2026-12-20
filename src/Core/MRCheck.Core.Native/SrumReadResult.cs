using System.Collections.Generic;
using MRCheck.Core.Collectors.Srum;

namespace MRCheck.Core.Native;

public sealed record SrumReadResult(bool Available, string? Reason, string? Error, IReadOnlyList<SrumRawRow> Rows, IReadOnlyDictionary<string, string> DeviceMap);
