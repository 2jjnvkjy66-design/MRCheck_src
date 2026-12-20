using System;
using MRCheck.Contracts;

namespace MRCheck.Client.Services;

public static class MetaBuilder
{
	public static ReportMeta Build(SystemInfo system, DateTimeOffset generatedAt, bool isAdmin, Consent? consent, string? connectionRoute = null)
	{
		return new ReportMeta
		{
			ToolVersion = system.ToolVersion,
			GeneratedAt = generatedAt,
			Hostname = system.Hostname,
			Username = system.Username,
			IsAdmin = isAdmin,
			Platform = system.Platform,
			Consent = consent,
			ConnectionRoute = connectionRoute
		};
	}
}
