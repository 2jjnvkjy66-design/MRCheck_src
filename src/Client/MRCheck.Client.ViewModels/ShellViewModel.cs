using CommunityToolkit.Mvvm.ComponentModel;
using MRCheck.Client.Services;

namespace MRCheck.Client.ViewModels;

public sealed class ShellViewModel : ObservableObject
{
	private readonly INavigationService _navigation;

	public ObservableObject? CurrentViewModel => _navigation.Current;

	public ShellViewModel(INavigationService navigation)
	{
		_navigation = navigation;
		_navigation.CurrentChanged += delegate
		{
			OnPropertyChanged("CurrentViewModel");
		};
		_navigation.NavigateTo<CodeEntryViewModel>();
	}
}
