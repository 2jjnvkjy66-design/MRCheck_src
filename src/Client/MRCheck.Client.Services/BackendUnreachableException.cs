using System;

namespace MRCheck.Client.Services;

public sealed class BackendUnreachableException : Exception
{
	public string Diagnostics { get; }

	public BackendUnreachableException(string diagnostics)
		: base("Не удалось связаться с сервером проверки.")
	{
		Diagnostics = diagnostics;
	}
}
