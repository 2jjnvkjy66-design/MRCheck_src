using System;

namespace MRCheck.Client.Services;

public sealed record BackendRoute(string Id, Uri BaseAddress, bool UseProxy);
