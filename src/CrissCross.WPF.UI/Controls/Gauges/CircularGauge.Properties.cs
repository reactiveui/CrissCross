// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Contains CircularGauge state and dependency-property wrappers.</summary>
public sealed partial class CircularGauge
{
    /// <summary>The name of the pointer path in the gauge template.</summary>
    private const string Pointer = nameof(Pointer);

    /// <summary>The layer that keeps the pointer above ticks and range segments.</summary>
    private const int PointerZIndex = 100_000;

    /// <summary>The layer just above the pointer where its cap appears.</summary>
    private const int PointerCapZIndex = PointerZIndex + 1;

    /// <summary>The gradient position of the range light's highlight.</summary>
    private const double RangeGradientStartOffset = 0.2;

    /// <summary>The gradient position where the color reaches the full range color.</summary>
    private const double RangeGradientMiddleOffset = 0.5;

    /// <summary>The gradient position that holds the full range color toward the end.</summary>
    private const double RangeGradientEndOffset = 0.8;

    /// <summary>The number of stops in the range light's gradient.</summary>
    private const int RangeGradientStopCount = 3;

    /// <summary>The degrees in a half turn, used to convert angles to radians.</summary>
    private const double SemiCircleDegrees = 180.0;

    /// <summary>The midpoint on each axis for centered render transforms.</summary>
    private const double CenterOrigin = 0.5;

    /// <summary>The delay between reading change checks, in milliseconds.</summary>
    private const int DetectionPollIntervalMilliseconds = 500;

    /// <summary>The uniform opacity used for all three range paths.</summary>
    private const double RangeSegmentOpacity = 0.65;

    /// <summary>The stroke width used to outline a range segment.</summary>
    private const double RangeSegmentStrokeThickness = 0.25;

    /// <summary>The layer for range paths beneath the pointer.</summary>
    private const int RangeSegmentZIndex = 150;

    /// <summary>The animation duration in milliseconds per degree of pointer movement.</summary>
    private const int AnimatingSpeedFactor = 6;

    /// <summary>The generated ticks and labels, tracked so a redraw can remove them.</summary>
    private readonly Hashtable _ht = [];

    /// <summary>Serializes pointer and reading updates made by property callbacks.</summary>
    private readonly object _lockObject = new();

    /// <summary>Initializes static members of the <see cref="CircularGauge"/> class.</summary>
    static CircularGauge() =>
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(CircularGauge),
            new FrameworkPropertyMetadata(typeof(CircularGauge)));

    /// <summary>Initializes a new instance of the <see cref="CircularGauge"/> class.</summary>
    public CircularGauge()
    {
        Loaded += static (sender, _) =>
        {
            var gauge = (CircularGauge)sender;
            if (gauge.DetectValueOrError)
            {
                gauge.StartDetection();
            }
        };
        Unloaded += static (sender, _) => ((CircularGauge)sender).StopDetection();
    }

    /// <summary>Gets or sets the border brush around the numerical reading.</summary>
    [Description("Gets or sets the display border colour.")]
    public Brush DisplayBorderColour
    {
        get => (Brush)GetValue(DisplayBorderColourProperty);
        set => SetValue(DisplayBorderColourProperty, value);
    }

    /// <summary>Gets or sets the source of the image shown on the dial.</summary>
    [Description("Gets/Sets the Gauge image source")]
    [Category("CrissCross Image")]
    public ImageSource ImageSource
    {
        get => (ImageSource)GetValue(ImageSourceProperty);
        set => SetValue(ImageSourceProperty, value);
    }

    /// <summary>Gets or sets the lower limit of the scale. The default is zero.</summary>
    [Description("Gets/Sets the Minimum Value")]
    [Category("CrissCross Important")]
    public double MinValue
    {
        get => (double)GetValue(MinValueProperty);
        set
        {
            SetValue(MinValueProperty, value);
            RefreshDialRange();
        }
    }

    /// <summary>Gets or sets the brush used for both scale ticks and their labels.</summary>
    [Description("Gets/Sets the Scale Label Foreground")]
    public Brush ScaleForeground
    {
        get => (Brush)GetValue(ScaleForegroundProperty);
        set => SetValue(ScaleForegroundProperty, value);
    }

    /// <summary>Gets or sets the brush behind the numerical reading.</summary>
    public Brush ValueBackground
    {
        get => (Brush)GetValue(ValueBackgroundProperty);
        set => SetValue(ValueBackgroundProperty, value);
    }
}
