// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>The layered button members.</content>
[TemplatePart(Name = IndicatorBorder.PartName, Type = typeof(Microsoft.UI.Xaml.Controls.Border))]
public partial class CommonRepeatButtonBase : ILayeredButton
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = DependencyProperty.Register(
        nameof(CornerRadius1),
        typeof(CornerRadius),
        typeof(CommonRepeatButtonBase),
        new(new CornerRadius(LayeredButtonDefaults.OuterCornerRadius)));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = DependencyProperty.Register(
        nameof(CornerRadius2),
        typeof(CornerRadius),
        typeof(CommonRepeatButtonBase),
        new(new CornerRadius(LayeredButtonDefaults.InnerCornerRadius)));

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = DependencyProperty.Register(
        nameof(FocusBorderThickness),
        typeof(Thickness),
        typeof(CommonRepeatButtonBase),
        new(new Thickness(LayeredButtonDefaults.FocusOutline), static (d, _) => ((CommonRepeatButtonBase)d).UpdateIndicator()));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty = DependencyProperty.Register(
        nameof(FocusBrush),
        typeof(Brush),
        typeof(CommonRepeatButtonBase),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Orange)));

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = DependencyProperty.Register(
        nameof(MinorBorderBrush1),
        typeof(Brush),
        typeof(CommonRepeatButtonBase),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.DimGray)));

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = DependencyProperty.Register(
        nameof(MinorBorderThickness1),
        typeof(Thickness),
        typeof(CommonRepeatButtonBase),
        new(new Thickness(0D)));

    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly DependencyProperty GlareBrushProperty = DependencyProperty.Register(
        nameof(GlareBrush),
        typeof(Brush),
        typeof(CommonRepeatButtonBase),
        new(null));

    /// <summary>The values that change.</summary>
    private CommonButtonBaseState _state;

    /// <summary>Gets or sets the outer corner radii supplied to the button style.</summary>
    /// <value>The radii in device-independent pixels. Each corner defaults to 3.</value>
    public CornerRadius CornerRadius1
    {
        get => (CornerRadius)GetValue(CornerRadius1Property);
        set => SetValue(CornerRadius1Property, value);
    }

    /// <summary>Gets or sets the inner corner radii supplied to the button style.</summary>
    /// <value>The radii in device-independent pixels. Each corner defaults to 2.</value>
    public CornerRadius CornerRadius2
    {
        get => (CornerRadius)GetValue(CornerRadius2Property);
        set => SetValue(CornerRadius2Property, value);
    }

    /// <summary>Gets or sets the hover outline thickness that also sets the basis for the focus outline.</summary>
    /// <value>The thickness on each edge in device-independent pixels. Each edge defaults to 2.</value>
    public Thickness FocusBorderThickness
    {
        get => (Thickness)GetValue(FocusBorderThicknessProperty);
        set => SetValue(FocusBorderThicknessProperty, value);
    }

    /// <summary>Gets or sets the brush supplied to the style for the focus outline.</summary>
    /// <value>The focus brush. The default is orange.</value>
    public Brush FocusBrush
    {
        get => (Brush)GetValue(FocusBrushProperty);
        set => SetValue(FocusBrushProperty, value);
    }

    /// <summary>Gets or sets the brush supplied to the style for the glare highlight.</summary>
    /// <value>The highlight brush, or null if no brush is set.</value>
    public Brush GlareBrush
    {
        get => (Brush)GetValue(GlareBrushProperty);
        set => SetValue(GlareBrushProperty, value);
    }

    /// <summary>Gets or sets the brush supplied to the style for the inner border.</summary>
    /// <value>The default brush uses the system dark control color.</value>
    public Brush MinorBorderBrush1
    {
        get => (Brush)GetValue(MinorBorderBrush1Property);
        set => SetValue(MinorBorderBrush1Property, value);
    }

    /// <summary>Gets or sets the thickness supplied to the style for the inner border.</summary>
    /// <value>The thickness in device-independent pixels. The default is zero.</value>
    public Thickness MinorBorderThickness1
    {
        get => (Thickness)GetValue(MinorBorderThickness1Property);
        set => SetValue(MinorBorderThickness1Property, value);
    }

    /// <summary>Gets a value indicating whether a thin focus outline moves inside the edge of the button.</summary>
    private protected virtual bool IsIndicatorInset => false;

    /// <summary>Records whether the pointer is over a button and redraws its indicator.</summary>
    /// <param name="button">The button.</param>
    /// <param name="isOver">Whether the pointer is over the button.</param>
    internal static void SetPointerOver(CommonRepeatButtonBase button, bool isOver)
    {
        button._state = button._state with { IsPointerOver = isOver };
        button.UpdateIndicator();
    }

    /// <summary>Finds a button style by its key.</summary>
    /// <param name="styleName">The resource key.</param>
    /// <returns>The style, or null if no dictionary has a style with the key.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static Style? ControlStyle(string styleName) => ThemeResources.FindStyle(styleName);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state = _state with { Indicator = GetTemplateChild(IndicatorBorder.PartName) as Microsoft.UI.Xaml.Controls.Border };
        UpdateIndicator();
    }

    /// <summary>Shows the focus outline.</summary>
    /// <param name="e">The focus event data.</param>
    protected override void OnGotFocus(RoutedEventArgs e)
    {
        base.OnGotFocus(e);
        UpdateIndicator();
    }

    /// <summary>Clears the focus outline.</summary>
    /// <param name="e">The focus event data.</param>
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        UpdateIndicator();
    }

    /// <summary>Shows the hover outline when the pointer enters the button.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);
        SetPointerOver(this, true);
    }

    /// <summary>Restores the focus outline if the button has focus, or clears the outline otherwise.</summary>
    /// <param name="e">The pointer event data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        SetPointerOver(this, false);
    }

    /// <summary>Applies the outline for the pointer and focus state.</summary>
    private void UpdateIndicator()
    {
        if (_state.Indicator is null)
        {
            return;
        }

        IndicatorBorder.Update(_state.Indicator, _state.IsPointerOver, FocusState != FocusState.Unfocused, FocusBorderThickness, IsIndicatorInset);
    }
}
