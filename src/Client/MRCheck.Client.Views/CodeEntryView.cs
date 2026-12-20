using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MRCheck.Client.Controls;

namespace MRCheck.Client.Views;

public class CodeEntryView : UserControl, IComponentConnector
{
	internal CodeCells CodeBox;

	private bool _contentLoaded;

	public CodeEntryView()
	{
		InitializeComponent();
		base.Loaded += delegate
		{
			CodeBox.FocusInput();
		};
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MRCheck.Client;V2026.12.10;component/views/codeentryview.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		if (connectionId == 1)
		{
			CodeBox = (CodeCells)target;
		}
		else
		{
			_contentLoaded = true;
		}
	}
}
