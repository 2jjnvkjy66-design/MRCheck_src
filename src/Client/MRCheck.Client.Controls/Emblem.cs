using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace MRCheck.Client.Controls;

public class Emblem : UserControl, IComponentConnector
{
	public static readonly DependencyProperty IconProperty = DependencyProperty.Register("Icon", typeof(Geometry), typeof(Emblem), new PropertyMetadata(null));

	public static readonly DependencyProperty ToneProperty = DependencyProperty.Register("Tone", typeof(EmblemTone), typeof(Emblem), new PropertyMetadata(EmblemTone.Normal, delegate(DependencyObject d, DependencyPropertyChangedEventArgs _)
	{
		((Emblem)d).ApplyTone();
	}));

	internal Ellipse Orbit;

	internal RotateTransform OrbitRotate;

	internal Border Tile;

	internal DropShadowEffect TileShadow;

	internal Path Glyph;

	private bool _contentLoaded;

	public Geometry? Icon
	{
		get
		{
			return (Geometry)GetValue(IconProperty);
		}
		set
		{
			SetValue(IconProperty, value);
		}
	}

	public EmblemTone Tone
	{
		get
		{
			return (EmblemTone)GetValue(ToneProperty);
		}
		set
		{
			SetValue(ToneProperty, value);
		}
	}

	public Emblem()
	{
		InitializeComponent();
		base.Loaded += delegate
		{
			ApplyTone();
		};
	}

	private void ApplyTone()
	{
		if (Tile != null)
		{
			switch (Tone)
			{
			case EmblemTone.Success:
				Tile.Background = (Brush)FindResource("Brush.EmblemSuccess");
				TileShadow.Color = Color.FromRgb(8, 192, byte.MaxValue);
				Glyph.Stroke = Brushes.White;
				break;
			case EmblemTone.Warn:
				Tile.Background = (Brush)FindResource("Brush.EmblemWarn");
				TileShadow.Color = Color.FromRgb(byte.MaxValue, 172, 77);
				Glyph.Stroke = (Brush)FindResource("Brush.WarnGlyph");
				Orbit.Visibility = Visibility.Collapsed;
				break;
			default:
				Tile.Background = (Brush)FindResource("Brush.Emblem");
				TileShadow.Color = Color.FromRgb(101, 66, byte.MaxValue);
				Glyph.Stroke = Brushes.White;
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MRCheck.Client;V2026.12.10;component/controls/emblem.xaml", UriKind.Relative);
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
			Orbit = (Ellipse)target;
			break;
		case 2:
			OrbitRotate = (RotateTransform)target;
			break;
		case 3:
			Tile = (Border)target;
			break;
		case 4:
			TileShadow = (DropShadowEffect)target;
			break;
		case 5:
			Glyph = (Path)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
