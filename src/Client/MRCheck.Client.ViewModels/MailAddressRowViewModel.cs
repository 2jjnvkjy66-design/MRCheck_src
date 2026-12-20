using CommunityToolkit.Mvvm.Input;

namespace MRCheck.Client.ViewModels;

public sealed class MailAddressRowViewModel
{
	public required string Email { get; set; }

	public required string Browser { get; set; }

	public required IRelayCommand CopyCommand { get; set; }

	public required IRelayCommand LookupCommand { get; set; }

	public required bool HasLookup { get; set; }

	public required string LookupHost { get; set; }
}
