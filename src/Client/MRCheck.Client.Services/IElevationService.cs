namespace MRCheck.Client.Services;

public interface IElevationService
{
	bool IsAdministrator();

	bool TryRelaunchAsAdministrator();
}
