// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a button with numeric increment/decrement functionality.</summary>
[System.Diagnostics.DebuggerDisplay("NumericPushButton: {NumericValue}")]
public partial class NumericPushButton : global::Avalonia.Controls.Button, IInteractiveButton
{
    /// <summary>Property for <see cref="NumericValue"/>.</summary>
    public static readonly StyledProperty<double> NumericValueProperty =
        AvaloniaProperty.Register<NumericPushButton, double>(nameof(NumericValue), 0.0);

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly StyledProperty<object?> IconProperty = Button.IconProperty.AddOwner<NumericPushButton>(new(coerce: IconElement.Coerce));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly StyledProperty<ControlAppearance> AppearanceProperty = Button.AppearanceProperty.AddOwner<NumericPushButton>();

    /// <summary>Property for <see cref="MouseOverBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBackgroundProperty = Button.MouseOverBackgroundProperty.AddOwner<NumericPushButton>();

    /// <summary>Property for <see cref="MouseOverBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBorderBrushProperty = Button.MouseOverBorderBrushProperty.AddOwner<NumericPushButton>();

    /// <summary>Property for <see cref="MouseOverForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverForegroundProperty = Button.MouseOverForegroundProperty.AddOwner<NumericPushButton>();

    /// <summary>Property for <see cref="PressedForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedForegroundProperty = Button.PressedForegroundProperty.AddOwner<NumericPushButton>();

    /// <summary>Property for <see cref="PressedBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBackgroundProperty = Button.PressedBackgroundProperty.AddOwner<NumericPushButton>();

    /// <summary>Property for <see cref="PressedBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBorderBrushProperty = Button.PressedBorderBrushProperty.AddOwner<NumericPushButton>();

    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static new readonly StyledProperty<CornerRadius> CornerRadiusProperty = Button.CornerRadiusProperty.AddOwner<NumericPushButton>();

    /// <summary>Gets or sets the numeric value.</summary>
    public double NumericValue
    {
        get => GetValue(NumericValueProperty);
        set => SetValue(NumericValueProperty, value);
    }
}
