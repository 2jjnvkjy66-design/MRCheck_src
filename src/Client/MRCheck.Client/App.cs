using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using MRCheck.Client.Configuration;
using MRCheck.Client.Services;
using MRCheck.Client.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MRCheck.Client;

public class App : Application
{
	private IServiceProvider _services;

	private bool _contentLoaded;

	protected override void OnStartup(StartupEventArgs e)
	{
		base.OnStartup(e);
		ServiceCollection services = new ServiceCollection();
		ConfigureServices(services);
		_services = services.BuildServiceProvider();
		IElevationService requiredService = _services.GetRequiredService<IElevationService>();
		if (!requiredService.IsAdministrator() && requiredService.TryRelaunchAsAdministrator())
		{
			Shutdown();
			return;
		}
		MainWindow requiredService2 = _services.GetRequiredService<MainWindow>();
		if (!requiredService.IsAdministrator())
		{
			ShowElevationRequired(requiredService);
		}
		requiredService2.Show();
	}

	private void ShowElevationRequired(IElevationService elevation)
	{
		IElevationService elevation2 = elevation;
		_services.GetRequiredService<INavigationService>().NavigateTo(new ErrorViewModel(ErrorKind.Rights, "err.rights.hero", "err.rights.title", "err.rights.paragraph", "err.rights.card", "common.retry", RequestElevation));
		void RequestElevation()
		{
			if (elevation2.TryRelaunchAsAdministrator())
			{
				Shutdown();
			}
		}
	}

	private static void ConfigureServices(IServiceCollection services)
	{
		services.AddSingleton((IServiceProvider _) => AppConfig.Load());
		services.AddSingleton<INavigationService, NavigationService>();
		services.AddSingleton<CheckSessionState>();
		services.AddSingleton<IElevationService, ElevationService>();
		services.AddSingleton((Func<IServiceProvider, IBackendConnection>)delegate(IServiceProvider sp)
		{
			AppConfig requiredService = sp.GetRequiredService<AppConfig>();
			Uri uri = new Uri(requiredService.BackendBaseUrl);
			return new BackendConnection(BackendConnection.BuildRoutes(uri, requiredService.FallbackPort, BackendConnection.SystemProxyApplies(uri)));
		});
		services.AddSingleton<IApiClient, ApiClient>();
		services.AddSingleton<MailScanHolder>();
		services.AddSingleton<ICollectionService, CollectionService>();
		services.AddSingleton<ShellViewModel>();
		services.AddSingleton<MainWindow>();
		services.AddTransient<ConsentViewModel>();
		services.AddTransient<CodeEntryViewModel>();
		services.AddTransient<AccountConfirmViewModel>();
		services.AddTransient<CollectingViewModel>();
		services.AddTransient<MailCheckViewModel>();
		services.AddTransient<CompletionViewModel>();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MRCheck.Client;V2026.12.10;component/app.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[STAThread]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}
}
