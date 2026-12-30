// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Contains the settings of the gauge.</summary>
public sealed partial class CircularGauge
{
    /// <summary>Gets or sets the border brush around the numerical reading.</summary>
    [Description("Gets or sets the display border colour.")]
    public Brush? DisplayBorderColour
    {
        get => (Brush?)GetValue(DisplayBorderColourProperty);
        set => SetValue(DisplayBorderColourProperty, value);
    }

    /// <summary>Gets or sets the source of the image shown on the dial.</summary>
    [Description("Gets/Sets the Gauge image source")]
    [Category("CrissCross Image")]
    public ImageSource? ImageSource
    {
        get => (ImageSource?)GetValue(ImageSourceProperty);
        set => SetValue(ImageSourceProperty, value);
    }

    /// <summary>Gets or sets the lower limit of the scale. The default is zero.</summary>
    [Description("Gets/Sets the Minimum Value")]
    [Category("CrissCross Important")]
    public double MinValue
    {
        get => (double)GetValue(MinValueProperty);
        set => SetValue(MinValueProperty, value);
    }

    /// <summary>Gets or sets the brush used for both scale ticks and their labels.</summary>
    /// <value>The brush, or null to use the foreground of the gauge.</value>
    [Description("Gets/Sets the Scale Label Foreground")]
    public Brush? ScaleForeground
    {
        get => (Brush?)GetValue(ScaleForegroundProperty);
        set => SetValue(ScaleForegroundProperty, value);
    }

    /// <summary>Gets the reading as text, with the requested number of decimal places.</summary>
    public string ValueText
    {
        get => (string)GetValue(ValueTextProperty);
        private set => SetValue(ValueTextProperty, value);
    }

    /// <summary>Gets or sets the brush behind the numerical reading.</summary>
    public Brush? ValueBackground
    {
        get => (Brush?)GetValue(ValueBackgroundProperty);
        set => SetValue(ValueBackgroundProperty, value);
    }
}
