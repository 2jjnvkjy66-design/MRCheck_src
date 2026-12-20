using System;

namespace MRCheck.Core.Collectors.Bam;

public sealed record BamRawRow(string AppPath, string UserSid, DateTime LastRunUtc);
