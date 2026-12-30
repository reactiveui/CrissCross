// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A toggle button that draws an outline while the pointer is over it or it has focus.</summary>
[TemplatePart(Name = IndicatorBorder.PartName, Type = typeof(Microsoft.UI.Xaml.Controls.Border))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class CommonToggleButtonBase : Microsoft.UI.Xaml.Controls.Primitives.ToggleButton
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = DependencyProperty.Register(
        nameof(CornerRadius1),
        typeof(CornerRadius),
        typeof(CommonToggleButtonBase),
        new(new CornerRadius(LayeredButtonDefaults.OuterCornerRadius)));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = DependencyProperty.Register(
        nameof(CornerRadius2),
        typeof(CornerRadius),
        typeof(CommonToggleButtonBase),
        new(new CornerRadius(LayeredButtonDefaults.InnerCornerRadius)));

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = DependencyProperty.Register(
        nameof(FocusBorderThickness),
        typeof(Thickness),
        typeof(CommonToggleButtonBase),
        new(new Thickness(LayeredButtonDefaults.FocusOutline), static (d, _) => ((CommonToggleButtonBase)d).UpdateIndicator()));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty = DependencyProperty.Register(
        nameof(FocusBrush),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.Orange)));

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = DependencyProperty.Register(
        nameof(MinorBorderBrush1),
        typeof(Brush),
        typeof(CommonToggleButtonBase),
        PropertyMetadata.Create(static () => new SolidColorBrush(Colors.DimGray)));

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = DependencyProperty.Register(
        nameof(MinorBorderThickness1),
        typeof(Thickness),
        typeof(CommonToggleButtonBase),
        new(new Thickness(0D)));

    /// <summary>The values that change.</summary>
    private CommonToggleButtonBaseState _state;

    /// <summary>Initializes a new instance of the <see cref="CommonToggleButtonBase"/> class.</summary>
    protected CommonToggleButtonBase() { }

    /// <summary>Initializes a new instance of the <see cref="CommonToggleButtonBase"/> class.</summary>
    /// <param name="styleName">The key of a style in the application resources or in this library.</param>
    protected CommonToggleButtonBase(string styleName)
        : this()
    {
        if (ControlStyle(styleName) is not { } style)
        {
            return;
        }

        Style = style;
    }

    /// <summary>Gets a value indicating whether a thin focus outline moves inside the edge of the button.</summary>
    private protected virtual bool IsIndicatorInset => false;

    /// <summary>Records whether the pointer is over a button and redraws its indicator.</summary>
    /// <param name="button">The button.</param>
    /// <param name="isOver">Whether the pointer is over the button.</param>
    internal static void SetPointerOver(CommonToggleButtonBase button, bool isOver)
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
