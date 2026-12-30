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

/// <summary>A button with a gel/glass-like appearance.</summary>
[System.Diagnostics.DebuggerDisplay("GelButton: {GlareBrush}")]
public partial class GelButton : global::Avalonia.Controls.Button, IInteractiveButton
{
    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> GlareBrushProperty =
        AvaloniaProperty.Register<GelButton, IBrush?>(nameof(GlareBrush));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> FocusBrushProperty =
        AvaloniaProperty.Register<GelButton, IBrush?>(nameof(FocusBrush), Brushes.Orange);

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly StyledProperty<Thickness> FocusBorderThicknessProperty =
        AvaloniaProperty.Register<GelButton, Thickness>(nameof(FocusBorderThickness), new(2.0));

    /// <summary>Property for <see cref="OuterCornerRadius"/>.</summary>
    public static readonly StyledProperty<CornerRadius> OuterCornerRadiusProperty =
        AvaloniaProperty.Register<GelButton, CornerRadius>(nameof(OuterCornerRadius), new(3.0));

    /// <summary>Property for <see cref="InnerCornerRadius"/>.</summary>
    public static readonly StyledProperty<CornerRadius> InnerCornerRadiusProperty =
        AvaloniaProperty.Register<GelButton, CornerRadius>(nameof(InnerCornerRadius), new(2.0));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly StyledProperty<object?> IconProperty = Button.IconProperty.AddOwner<GelButton>(new(coerce: IconElement.Coerce));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly StyledProperty<ControlAppearance> AppearanceProperty = Button.AppearanceProperty.AddOwner<GelButton>();

    /// <summary>Property for <see cref="MouseOverBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBackgroundProperty = Button.MouseOverBackgroundProperty.AddOwner<GelButton>();

    /// <summary>Property for <see cref="MouseOverBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBorderBrushProperty = Button.MouseOverBorderBrushProperty.AddOwner<GelButton>();

    /// <summary>Property for <see cref="MouseOverForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverForegroundProperty = Button.MouseOverForegroundProperty.AddOwner<GelButton>();

    /// <summary>Property for <see cref="PressedForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedForegroundProperty = Button.PressedForegroundProperty.AddOwner<GelButton>();

    /// <summary>Property for <see cref="PressedBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBackgroundProperty = Button.PressedBackgroundProperty.AddOwner<GelButton>();

    /// <summary>Property for <see cref="PressedBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBorderBrushProperty = Button.PressedBorderBrushProperty.AddOwner<GelButton>();

    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static new readonly StyledProperty<CornerRadius> CornerRadiusProperty = Button.CornerRadiusProperty.AddOwner<GelButton>();
}
