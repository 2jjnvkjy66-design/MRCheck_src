using System;

namespace MRCheck.Core.Collectors.UserAssist;

public sealed record UserAssistRawRow(string Name, int RunCount, DateTime? LastRunUtc, bool IsShortcut);
