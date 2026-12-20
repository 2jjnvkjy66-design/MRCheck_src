using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MRCheck.Client.Services;

public sealed record SystemInfo
{
	public string ToolVersion { get; set; } = "";


	public string Hostname { get; set; } = "";


	public string Username { get; set; } = "";


	public string Platform { get; set; } = "";


	public static string ClientVersion { get; } = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0.0.0";


	public static SystemInfo Current()
	{
		return new SystemInfo
		{
			ToolVersion = ClientVersion,
			Hostname = Environment.MachineName,
			Username = Environment.UserName,
			Platform = RuntimeInformation.OSDescription
		};
	}

	[CompilerGenerated]
	private SystemInfo(SystemInfo original)
	{
		ToolVersion = original.ToolVersion;
		Hostname = original.Hostname;
		Username = original.Username;
		Platform = original.Platform;
	}

	public SystemInfo()
	{
	}
}
