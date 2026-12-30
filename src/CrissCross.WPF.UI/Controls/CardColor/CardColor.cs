// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays a color swatch with a title and subtitle.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class CardColor : System.Windows.Controls.Control
{
    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(Color),
        typeof(CardColor),
        new(Color.FromArgb(0, 0, 0, 0), OnColorPropertyChanged));

    /// <summary>Property for <see cref="Brush"/>.</summary>
    public static readonly DependencyProperty BrushProperty = DependencyProperty.Register(
        nameof(Brush),
        typeof(Brush),
        typeof(CardColor),
        new(new SolidColorBrush { Color = Color.FromArgb(0, 0, 0, 0) }, OnBrushPropertyChanged));

    /// <summary>Property for <see cref="CardBrush"/>.</summary>
    public static readonly DependencyProperty CardBrushProperty = DependencyProperty.Register(
        nameof(CardBrush),
        typeof(Brush),
        typeof(CardColor),
        new(new SolidColorBrush { Color = Color.FromArgb(0, 0, 0, 0) }));

    /// <summary>Notifies the card when its subtitle changes.</summary>
    /// <param name="d">The card whose subtitle changed.</param>
    /// <param name="e">The property change. The callback does not use its contents.</param>
    private static void OnSubtitlePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        ((CardColor)d).OnSubtitlePropertyChanged();
    }

    /// <summary>Notifies the card when its solid swatch color changes.</summary>
    /// <param name="d">The card whose color changed.</param>
    /// <param name="e">The property change. The callback does not use its contents.</param>
    private static void OnColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        ((CardColor)d).OnColorPropertyChanged();
    }

    /// <summary>Notifies the card when its swatch brush changes.</summary>
    /// <param name="d">The card whose brush changed.</param>
    /// <param name="e">The property change. The callback does not use its contents.</param>
    private static void OnBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        _ = e;
        ((CardColor)d).OnBrushPropertyChanged();
    }
}
