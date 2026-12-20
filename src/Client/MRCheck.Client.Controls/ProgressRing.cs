using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MRCheck.Client.Controls;

public sealed class ProgressRing : FrameworkElement
{
	private static readonly Duration TransitionDuration = new Duration(TimeSpan.FromMilliseconds(350.0));

	private static readonly Color[] Stops = new Color[3]
	{
		Color.FromRgb(101, 66, byte.MaxValue),
		Color.FromRgb(8, 192, byte.MaxValue),
		Color.FromRgb(97, 240, 99)
	};

	public static readonly DependencyProperty TargetProperty = DependencyProperty.Register("Target", typeof(double), typeof(ProgressRing), new PropertyMetadata(0.0, OnTargetChanged));

	public static readonly DependencyProperty FractionProperty = DependencyProperty.Register("Fraction", typeof(double), typeof(ProgressRing), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty RingThicknessProperty = DependencyProperty.Register("RingThickness", typeof(double), typeof(ProgressRing), new FrameworkPropertyMetadata(18.0, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty TrackBrushProperty = DependencyProperty.Register("TrackBrush", typeof(Brush), typeof(ProgressRing), new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty ShowTrackProperty = DependencyProperty.Register("ShowTrack", typeof(bool), typeof(ProgressRing), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty ShowTextProperty = DependencyProperty.Register("ShowText", typeof(bool), typeof(ProgressRing), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty PercentBrushProperty = DependencyProperty.Register("PercentBrush", typeof(Brush), typeof(ProgressRing), new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty SuffixBrushProperty = DependencyProperty.Register("SuffixBrush", typeof(Brush), typeof(ProgressRing), new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsRender));

	public static readonly DependencyProperty PercentFontFamilyProperty = DependencyProperty.Register("PercentFontFamily", typeof(FontFamily), typeof(ProgressRing), new FrameworkPropertyMetadata(new FontFamily("Segoe UI"), FrameworkPropertyMetadataOptions.AffectsRender));

	public double Target
	{
		get
		{
			return (double)GetValue(TargetProperty);
		}
		set
		{
			SetValue(TargetProperty, value);
		}
	}

	public double Fraction
	{
		get
		{
			return (double)GetValue(FractionProperty);
		}
		set
		{
			SetValue(FractionProperty, value);
		}
	}

	public double RingThickness
	{
		get
		{
			return (double)GetValue(RingThicknessProperty);
		}
		set
		{
			SetValue(RingThicknessProperty, value);
		}
	}

	public Brush TrackBrush
	{
		get
		{
			return (Brush)GetValue(TrackBrushProperty);
		}
		set
		{
			SetValue(TrackBrushProperty, value);
		}
	}

	public bool ShowTrack
	{
		get
		{
			return (bool)GetValue(ShowTrackProperty);
		}
		set
		{
			SetValue(ShowTrackProperty, value);
		}
	}

	public bool ShowText
	{
		get
		{
			return (bool)GetValue(ShowTextProperty);
		}
		set
		{
			SetValue(ShowTextProperty, value);
		}
	}

	public Brush PercentBrush
	{
		get
		{
			return (Brush)GetValue(PercentBrushProperty);
		}
		set
		{
			SetValue(PercentBrushProperty, value);
		}
	}

	public Brush SuffixBrush
	{
		get
		{
			return (Brush)GetValue(SuffixBrushProperty);
		}
		set
		{
			SetValue(SuffixBrushProperty, value);
		}
	}

	public FontFamily PercentFontFamily
	{
		get
		{
			return (FontFamily)GetValue(PercentFontFamilyProperty);
		}
		set
		{
			SetValue(PercentFontFamilyProperty, value);
		}
	}

	private static void OnTargetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((ProgressRing)d).BeginAnimation(animation: new DoubleAnimation(Math.Clamp((double)e.NewValue, 0.0, 1.0), TransitionDuration)
		{
			EasingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			},
			FillBehavior = FillBehavior.HoldEnd
		}, dp: FractionProperty);
	}

	public static Color GradientAt(double t)
	{
		t = Math.Clamp(t, 0.0, 1.0);
		int num = ((!(t < 0.5)) ? 1 : 0);
		double local = ((t < 0.5) ? (t / 0.5) : ((t - 0.5) / 0.5));
		Color color = Stops[num];
		Color color2 = Stops[num + 1];
		return Color.FromRgb(Lerp(color.R, color2.R), Lerp(color.G, color2.G), Lerp(color.B, color2.B));
		byte Lerp(byte x, byte y)
		{
			return (byte)Math.Round((double)(int)x + (double)(y - x) * local);
		}
	}

	protected override void OnRender(DrawingContext dc)
	{
		double actualWidth = base.ActualWidth;
		double actualHeight = base.ActualHeight;
		if (actualWidth <= 0.0 || actualHeight <= 0.0)
		{
			return;
		}
		double ringThickness = RingThickness;
		Point center = new Point(actualWidth / 2.0, actualHeight / 2.0);
		double r = (Math.Min(actualWidth, actualHeight) - ringThickness) / 2.0;
		if (r <= 0.0)
		{
			return;
		}
		if (ShowTrack)
		{
			dc.DrawEllipse(null, new Pen(TrackBrush, ringThickness), center, r, r);
		}
		double num = Math.Clamp(Fraction, 0.0, 1.0);
		if (num > 0.0001)
		{
			double num2 = num * 360.0;
			int num3 = Math.Max(2, (int)Math.Ceiling(num2 / 3.0));
			double num4 = num2 / (double)num3;
			for (int i = 0; i < num3; i++)
			{
				double num5 = (double)i * num4;
				double num6 = Math.Min(num2, num5 + num4 + 0.6);
				Pen pen = new Pen(new SolidColorBrush(GradientAt((num5 + num4 / 2.0) / num2)), ringThickness)
				{
					StartLineCap = PenLineCap.Flat,
					EndLineCap = PenLineCap.Flat
				};
				PathFigure pathFigure = new PathFigure
				{
					StartPoint = At(num5),
					IsClosed = false
				};
				pathFigure.Segments.Add(new ArcSegment(At(num6), new Size(r, r), 0.0, num6 - num5 > 180.0, SweepDirection.Clockwise, isStroked: true));
				PathGeometry pathGeometry = new PathGeometry();
				pathGeometry.Figures.Add(pathFigure);
				dc.DrawGeometry(null, pen, pathGeometry);
			}
			dc.DrawEllipse(new SolidColorBrush(Stops[0]), null, At(0.0), ringThickness / 2.0, ringThickness / 2.0);
			dc.DrawEllipse(new SolidColorBrush(GradientAt(1.0)), null, At(num2), ringThickness / 2.0, ringThickness / 2.0);
		}
		if (ShowText)
		{
			DrawPercent(dc, center, num);
		}
		Point At(double deg)
		{
			double num7 = (deg - 90.0) * Math.PI / 180.0;
			return new Point(center.X + r * Math.Cos(num7), center.Y + r * Math.Sin(num7));
		}
	}

	private void DrawPercent(DrawingContext dc, Point center, double frac)
	{
		string textToFormat = ((int)Math.Round(frac * 100.0)).ToString(CultureInfo.InvariantCulture);
		double pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		Typeface typeface = new Typeface(PercentFontFamily, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 52.0, PercentBrush, pixelsPerDip);
		FormattedText formattedText2 = new FormattedText("%", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 24.0, SuffixBrush, pixelsPerDip);
		double num = center.X - formattedText.Width / 2.0;
		double num2 = center.Y - formattedText.Height / 2.0;
		dc.DrawText(formattedText, new Point(num, num2));
		dc.DrawText(formattedText2, new Point(num + formattedText.Width + 2.0, num2 + (formattedText.Baseline - formattedText2.Baseline)));
	}
}
