using System.IO;

namespace MRCheck.Core.Native;

public sealed class RawNtfsException : IOException
{
	public RawNtfsException(string message)
		: base(message)
	{
	}
}
