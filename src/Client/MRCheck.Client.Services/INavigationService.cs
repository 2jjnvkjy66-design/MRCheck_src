using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MRCheck.Client.Services;

public interface INavigationService
{
	ObservableObject? Current { get; }

	event Action? CurrentChanged;

	void NavigateTo<TViewModel>() where TViewModel : ObservableObject;

	void NavigateTo(ObservableObject viewModel);
}
