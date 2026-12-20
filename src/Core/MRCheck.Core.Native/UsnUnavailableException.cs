using System;

namespace MRCheck.Core.Native;

public sealed class UsnUnavailableException : Exception
{
	public UsnUnavailableException(string message)
		: base(message)
	{
	}
}
