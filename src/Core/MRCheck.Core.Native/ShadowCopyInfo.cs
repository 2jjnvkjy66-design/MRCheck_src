using System;

namespace MRCheck.Core.Native;

public sealed record ShadowCopyInfo(string DeviceObject, DateTimeOffset? InstallDate, string? VolumeName);
