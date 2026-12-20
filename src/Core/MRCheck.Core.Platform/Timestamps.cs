using System;

namespace MRCheck.Core.Platform;

public readonly record struct Timestamps(DateTimeOffset? Created, DateTimeOffset? Modified);
