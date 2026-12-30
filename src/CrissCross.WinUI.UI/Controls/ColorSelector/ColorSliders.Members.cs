// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class ColorSliders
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

    /// <summary>Gets or sets the step of an arrow key or a wheel notch, in the units of each slider. The default is 1.</summary>
    public double SmallChange
    {
        get => (double)GetValue(SmallChangeProperty);
        set => SetValue(SmallChangeProperty, value);
    }
}
