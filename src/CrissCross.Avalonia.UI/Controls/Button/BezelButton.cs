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

/// <summary>A button with a beveled/bezel appearance.</summary>
[System.Diagnostics.DebuggerDisplay("BezelButton: {GlareBrush}")]
public partial class BezelButton : global::Avalonia.Controls.Button, IInteractiveButton
{
    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> GlareBrushProperty =
        AvaloniaProperty.Register<BezelButton, IBrush?>(nameof(GlareBrush));

    /// <summary>Property for <see cref="GlareOpacityMask"/>.</summary>
    public static readonly StyledProperty<IBrush?> GlareOpacityMaskProperty =
        AvaloniaProperty.Register<BezelButton, IBrush?>(nameof(GlareOpacityMask));

    /// <summary>Property for <see cref="PressedBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBrushProperty =
        AvaloniaProperty.Register<BezelButton, IBrush?>(nameof(PressedBrush));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> FocusBrushProperty =
        AvaloniaProperty.Register<BezelButton, IBrush?>(nameof(FocusBrush), Brushes.Orange);

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly StyledProperty<Thickness> FocusBorderThicknessProperty =
        AvaloniaProperty.Register<BezelButton, Thickness>(nameof(FocusBorderThickness), new(2.0));

    /// <summary>Property for <see cref="OuterCornerRadius"/>.</summary>
    public static readonly StyledProperty<CornerRadius> OuterCornerRadiusProperty =
        AvaloniaProperty.Register<BezelButton, CornerRadius>(nameof(OuterCornerRadius), new(3.0));

    /// <summary>Property for <see cref="InnerCornerRadius"/>.</summary>
    public static readonly StyledProperty<CornerRadius> InnerCornerRadiusProperty =
        AvaloniaProperty.Register<BezelButton, CornerRadius>(nameof(InnerCornerRadius), new(2.0));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly StyledProperty<object?> IconProperty = Button.IconProperty.AddOwner<BezelButton>(new(coerce: IconElement.Coerce));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly StyledProperty<ControlAppearance> AppearanceProperty = Button.AppearanceProperty.AddOwner<BezelButton>();

    /// <summary>Property for <see cref="MouseOverBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBackgroundProperty = Button.MouseOverBackgroundProperty.AddOwner<BezelButton>();

    /// <summary>Property for <see cref="MouseOverBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBorderBrushProperty = Button.MouseOverBorderBrushProperty.AddOwner<BezelButton>();

    /// <summary>Property for <see cref="MouseOverForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverForegroundProperty = Button.MouseOverForegroundProperty.AddOwner<BezelButton>();

    /// <summary>Property for <see cref="PressedForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedForegroundProperty = Button.PressedForegroundProperty.AddOwner<BezelButton>();

    /// <summary>Property for <see cref="PressedBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBackgroundProperty = Button.PressedBackgroundProperty.AddOwner<BezelButton>();

    /// <summary>Property for <see cref="PressedBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBorderBrushProperty = Button.PressedBorderBrushProperty.AddOwner<BezelButton>();

    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static new readonly StyledProperty<CornerRadius> CornerRadiusProperty = Button.CornerRadiusProperty.AddOwner<BezelButton>();

    /// <summary>Gets or sets the glare brush.</summary>
    public IBrush? GlareBrush
    {
        get => GetValue(GlareBrushProperty);
        set => SetValue(GlareBrushProperty, value);
    }

    /// <summary>Gets or sets the glare opacity mask.</summary>
    public IBrush? GlareOpacityMask
    {
        get => GetValue(GlareOpacityMaskProperty);
        set => SetValue(GlareOpacityMaskProperty, value);
    }

    /// <summary>Gets or sets the pressed brush.</summary>
    public IBrush? PressedBrush
    {
        get => GetValue(PressedBrushProperty);
        set => SetValue(PressedBrushProperty, value);
    }
}
