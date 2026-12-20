using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using MRCheck.Client.Services;
using MRCheck.Client.ViewModels;

namespace MRCheck.Client;

public class MainWindow : Window, IComponentConnector
{
	private const double DesignWidth = 1040.0;

	private const double DesignHeight = 680.0;

	internal Border RootBorder;

	internal ScaleTransform RootScale;

	internal Grid RootGrid;

	private bool _contentLoaded;

	public string Version => "v" + SystemInfo.ClientVersion;

	public MainWindow(ShellViewModel shell)
	{
		InitializeComponent();
		base.DataContext = shell;
		base.Loaded += delegate
		{
			BringToForeground();
		};
	}

	private void OnMinimize(object sender, RoutedEventArgs e)
	{
		SystemCommands.MinimizeWindow(this);
	}

	private void OnClose(object sender, RoutedEventArgs e)
	{
		SystemCommands.CloseWindow(this);
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		EnableRoundedCorners();
		ApplyDesignSize(1040.0, 680.0);
	}

	private void EnableRoundedCorners()
	{
		try
		{
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle != IntPtr.Zero)
			{
				int value = 2;
				DwmSetWindowAttribute(handle, 33, ref value, 4);
			}
		}
		catch
		{
		}
	}

	private void ApplyDesignSize(double width, double height)
	{
		RootGrid.Width = width - 2.0;
		RootGrid.Height = height - 2.0;
		Rect workArea = SystemParameters.WorkArea;
		double num = ((workArea.Width > 0.0 && workArea.Height > 0.0) ? Math.Min(1.0, Math.Min(workArea.Width / width, (workArea.Height - 2.0) / height)) : 1.0);
		RootScale.ScaleX = num;
		RootScale.ScaleY = num;
		base.Width = width * num;
		base.Height = height * num;
		if (workArea.Width > 0.0 && workArea.Height > 0.0)
		{
			base.Left = workArea.Left + (workArea.Width - base.Width) / 2.0;
			base.Top = workArea.Top + (workArea.Height - base.Height) / 2.0;
		}
	}

	private void BringToForeground()
	{
		if (base.WindowState == WindowState.Minimized)
		{
			base.WindowState = WindowState.Normal;
		}
		Activate();
		base.Topmost = true;
		base.Topmost = false;
		nint handle = new WindowInteropHelper(this).Handle;
		if (handle != IntPtr.Zero)
		{
			SetForegroundWindow(handle);
		}
		Focus();
	}

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(nint hwnd);

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(nint hwnd, int attr, ref int value, int size);

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MRCheck.Client;V2026.12.10;component/mainwindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			RootBorder = (Border)target;
			break;
		case 2:
			RootScale = (ScaleTransform)target;
			break;
		case 3:
			RootGrid = (Grid)target;
			break;
		case 4:
			((Button)target).Click += OnMinimize;
			break;
		case 5:
			((Button)target).Click += OnClose;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
