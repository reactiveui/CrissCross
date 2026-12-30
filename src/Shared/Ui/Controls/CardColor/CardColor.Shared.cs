// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using System.Runtime.CompilerServices;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class CardColor
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(CardColor),
        new(string.Empty));

    /// <summary>Property for <see cref="Subtitle"/>.</summary>
    public static readonly DependencyProperty SubtitleProperty = DependencyProperty.Register(
        nameof(Subtitle),
        typeof(string),
        typeof(CardColor),
        new(string.Empty, OnSubtitlePropertyChanged));

    /// <summary>Property for <see cref="SubtitleFontSize"/>.</summary>
    public static readonly DependencyProperty SubtitleFontSizeProperty = DependencyProperty.Register(
        nameof(SubtitleFontSize),
        typeof(double),
        typeof(CardColor),
        new(11.0D));

    /// <summary>Gets or sets the main text displayed below the color.</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the text shown below the title. The default is an empty string.</summary>
    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    /// <summary>Gets or sets the subtitle font size in device-independent pixels. The default is 11.</summary>
    public double SubtitleFontSize
    {
        get => (double)GetValue(SubtitleFontSizeProperty);
        set => SetValue(SubtitleFontSizeProperty, value);
    }

    /// <summary>Gets or sets the solid color for the swatch. Changing it replaces <see cref="CardBrush"/>.</summary>
    public Color Color
    {
        get => (Color)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Gets or sets a brush for the swatch. Changing it replaces <see cref="CardBrush"/> without changing <see cref="Color"/>.</summary>
    public Brush Brush
    {
        get => (Brush)GetValue(BrushProperty);
        set => SetValue(BrushProperty, value);
    }

    /// <summary>Gets the brush the swatch displays. The default is transparent.</summary>
    public Brush CardBrush
    {
        get => (Brush)GetValue(CardBrushProperty);
        internal set => SetValue(CardBrushProperty, value);
    }

    /// <summary>Lets a derived control respond to subtitle changes. The default implementation does nothing.</summary>
    protected virtual void OnSubtitlePropertyChanged() { }

    /// <summary>Updates the swatch to use a solid brush in the new color.</summary>
    protected virtual void OnColorPropertyChanged() => CardBrush = new SolidColorBrush(Color);

    /// <summary>Updates the swatch to use the new brush.</summary>
    protected virtual void OnBrushPropertyChanged() => CardBrush = Brush;
}
