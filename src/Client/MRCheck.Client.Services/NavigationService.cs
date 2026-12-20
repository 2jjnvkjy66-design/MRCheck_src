using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace MRCheck.Client.Services;

public sealed class NavigationService : INavigationService
{
	private readonly IServiceProvider _services;

	public ObservableObject? Current { get; private set; }

	public event Action? CurrentChanged;

	public NavigationService(IServiceProvider services)
	{
		_services = services;
	}

	public void NavigateTo<TViewModel>() where TViewModel : ObservableObject
	{
		NavigateTo(_services.GetRequiredService<TViewModel>());
	}

	public void NavigateTo(ObservableObject viewModel)
	{
		Current = viewModel;
		this.CurrentChanged?.Invoke();
	}
}
