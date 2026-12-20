using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using MRCheck.Client.Localization;

namespace MRCheck.Client.Controls;

public class LanguageSwitcher : UserControl, IComponentConnector
{
	internal ToggleButton Toggle;

	internal Popup Pop;

	private bool _contentLoaded;

	public LanguageSwitcher()
	{
		InitializeComponent();
		Pop.CustomPopupPlacementCallback = PlacePopup;
	}

	private static CustomPopupPlacement[] PlacePopup(Size popupSize, Size targetSize, Point offset)
	{
		double x = targetSize.Width - popupSize.Width;
		double y = targetSize.Height + 6.0;
		return new CustomPopupPlacement[1]
		{
			new CustomPopupPlacement(new Point(x, y), PopupPrimaryAxis.Horizontal)
		};
	}

	private void OnRu(object sender, RoutedEventArgs e)
	{
		Select(AppLanguage.Ru);
	}

	private void OnEn(object sender, RoutedEventArgs e)
	{
		Select(AppLanguage.En);
	}

	private void Select(AppLanguage lang)
	{
		Loc.Current.Language = lang;
		Pop.IsOpen = false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MRCheck.Client;V2026.12.10;component/controls/languageswitcher.xaml", UriKind.Relative);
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
			Toggle = (ToggleButton)target;
			break;
		case 2:
			Pop = (Popup)target;
			break;
		case 3:
			((Button)target).Click += OnRu;
			break;
		case 4:
			((Button)target).Click += OnEn;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
