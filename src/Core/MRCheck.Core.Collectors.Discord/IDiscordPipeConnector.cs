using System.IO;

namespace MRCheck.Core.Collectors.Discord;

public interface IDiscordPipeConnector
{
	bool Exists(int n);

	Stream? Connect(int n, int timeoutMs);
}
