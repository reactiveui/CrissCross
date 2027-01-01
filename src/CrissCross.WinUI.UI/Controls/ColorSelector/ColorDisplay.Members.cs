// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ButtonBase = Microsoft.UI.Xaml.Controls.Primitives.ButtonBase;
using CornerRadius = Microsoft.UI.Xaml.CornerRadius;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class ColorDisplay
{
    /// <inheritdoc/>
    public event EventHandler<ColorRoutedEventArgs>? ColorChanged;

    /// <summary>Gets or sets the state of the color.</summary>
    public ColorState ColorState
    {
        get => (ColorState)GetValue(ColorStateProperty);
        set => SetValue(ColorStateProperty, value);
    }

    /// <summary>Gets or sets the selected color.</summary>
    public Windows.UI.Color SelectedColor
    {
        get => (Windows.UI.Color)GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    /// <summary>Gets or sets the color as channels that a template can bind.</summary>
    public NotifyableColor Color
    {
        get
        {
            if (GetValue(ColorProperty) is NotifyableColor color)
            {
                return color;
            }

            color = new(this);
            SetValue(ColorProperty, color);
            return color;
        }

        set => SetValue(ColorProperty, value);
    }

    /// <summary>Gets or sets the state of the second color.</summary>
    public ColorState SecondColorState
    {
        get => (ColorState)GetValue(SecondColorStateProperty);
        set => SetValue(SecondColorStateProperty, value);
    }

    /// <summary>Gets or sets the second color as channels that a template can bind.</summary>
    public NotifyableColor SecondColor
    {
        get => field ??= new(new SecondColorDecorator(this));
        set;
    }

    /// <summary>Gets or sets the second color.</summary>
    public Windows.UI.Color SecondaryColor
    {
        get => (Windows.UI.Color)GetValue(SecondaryColorProperty);
        set => SetValue(SecondaryColorProperty, value);
    }

    /// <summary>Gets or sets the state of the hint color.</summary>
    public ColorState HintColorState
    {
        get => (ColorState)GetValue(HintColorStateProperty);
        set => SetValue(HintColorStateProperty, value);
    }

    /// <summary>Gets or sets the hint color as channels that a template can bind.</summary>
    public NotifyableColor HintNotifyableColor
    {
        get => field ??= new(new HintColorDecorator(this));
        set;
    }

    /// <summary>Gets or sets the hint color.</summary>
    public Windows.UI.Color HintColor
    {
        get => (Windows.UI.Color)GetValue(HintColorProperty);
        set => SetValue(HintColorProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the hint color is offered.</summary>
    public bool UseHintColor
    {
        get => (bool)GetValue(UseHintColorProperty);
        set => SetValue(UseHintColorProperty, BooleanBoxes.Of(value));
    }

    /// <inheritdoc/>
    ref PickerControlBaseState IColorPickerHost.PickerState => ref _picker;

    /// <inheritdoc/>
    NotifyableColor? IColorPickerHost.ExistingColor => GetValue(ColorProperty) as NotifyableColor;

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void SwapColors() => ColorPickers.Swap(this);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void SetMainColorFromHintColor() => ColorState = HintColorState;
}
