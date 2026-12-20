namespace MRCheck.Core.Native;

internal interface IRawVolume
{
	long Cluster { get; }

	byte[] Read(long offset, int len);
}
