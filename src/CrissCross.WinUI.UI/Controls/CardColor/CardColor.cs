// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a color swatch with a title and subtitle.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplatePart(Name = SwatchPart, Type = typeof(FrameworkElement))]
public partial class CardColor : Microsoft.UI.Xaml.Controls.Control
{
    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(Color),
        typeof(CardColor),
        new(default(Color), OnColorPropertyChanged));

    /// <summary>Property for <see cref="Brush"/>.</summary>
    public static readonly DependencyProperty BrushProperty = DependencyProperty.Register(
        nameof(Brush),
        typeof(Brush),
        typeof(CardColor),
        PropertyMetadata.Create(CreateTransparentBrush, OnBrushPropertyChanged));

    /// <summary>Property for <see cref="CardBrush"/>.</summary>
    public static readonly DependencyProperty CardBrushProperty = DependencyProperty.Register(
        nameof(CardBrush),
        typeof(Brush),
        typeof(CardColor),
        PropertyMetadata.Create(CreateTransparentBrush));

    /// <summary>The name of the element that shows the color.</summary>
    private const string SwatchPart = "PART_Swatch";

    /// <summary>Follows the size of the swatch.</summary>
    private static readonly SizeChangedEventHandler SwatchSizeChanged = OnSwatchSizeChanged;

    /// <summary>The values that change.</summary>
    private CardColorState _state;

    /// <summary>Initializes a new instance of the <see cref="CardColor"/> class.</summary>
    public CardColor() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(CardColor));

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_state.Swatch is not null)
        {
            _state.Swatch.SizeChanged -= SwatchSizeChanged;
        }

        _state = _state with { Swatch = GetTemplateChild(SwatchPart) as FrameworkElement };
        if (_state.Swatch is null)
        {
            return;
        }

        _state.Swatch.SizeChanged += SwatchSizeChanged;
    }

    /// <summary>Notifies the card when its subtitle changes.</summary>
    /// <param name="d">The card whose subtitle changed.</param>
    /// <param name="e">The property change. The callback does not use its contents.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnSubtitlePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((CardColor)d).OnSubtitlePropertyChanged();

    /// <summary>Notifies the card when its solid swatch color changes.</summary>
    /// <param name="d">The card whose color changed.</param>
    /// <param name="e">The property change. The callback does not use its contents.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((CardColor)d).OnColorPropertyChanged();

    /// <summary>Notifies the card when its swatch brush changes.</summary>
    /// <param name="d">The card whose brush changed.</param>
    /// <param name="e">The property change. The callback does not use its contents.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((CardColor)d).OnBrushPropertyChanged();

    /// <summary>Creates the default brush of the swatch.</summary>
    /// <returns>A transparent brush.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static object CreateTransparentBrush() => new SolidColorBrush(default(Color));

    /// <summary>Keeps the swatch at least as high as it is wide.</summary>
    /// <param name="sender">The swatch.</param>
    /// <param name="e">The new size.</param>
    private static void OnSwatchSizeChanged(object sender, SizeChangedEventArgs e) => ((FrameworkElement)sender).MinHeight = e.NewSize.Width;
}
