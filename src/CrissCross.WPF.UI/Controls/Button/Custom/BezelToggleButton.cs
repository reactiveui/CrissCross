// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A toggle button with a raised border of two layers and a glare highlight.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class BezelToggleButton : System.Windows.Controls.Primitives.ToggleButton, ILayeredButton
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = LayeredButtonProperties.CornerRadius1Property.AddOwner(typeof(BezelToggleButton));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = LayeredButtonProperties.CornerRadius2Property.AddOwner(typeof(BezelToggleButton));

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = LayeredButtonProperties.FocusBorderThicknessProperty.AddOwner(typeof(BezelToggleButton));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty = LayeredButtonProperties.FocusBrushProperty.AddOwner(typeof(BezelToggleButton));

    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly DependencyProperty GlareBrushProperty = LayeredButtonProperties.GlareBrushProperty.AddOwner(typeof(BezelToggleButton));

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = LayeredButtonProperties.MinorBorderBrush1Property.AddOwner(typeof(BezelToggleButton));

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = LayeredButtonProperties.MinorBorderThickness1Property.AddOwner(typeof(BezelToggleButton));

    /// <summary>The glare opacity mask property.</summary>
    public static readonly DependencyProperty GlareOpacityMaskProperty = DependencyProperty.Register(
        nameof(GlareOpacityMask),
        typeof(Brush),
        typeof(BezelToggleButton),
        new(null));

    /// <summary>The minor background property.</summary>
    public static readonly DependencyProperty MinorBackground1Property = DependencyProperty.Register(
        nameof(MinorBackground1),
        typeof(Brush),
        typeof(BezelToggleButton),
        new(null));

    /// <summary>The pressed brush property.</summary>
    public static readonly DependencyProperty PressedBrushProperty = DependencyProperty.Register(
        nameof(PressedBrush),
        typeof(Brush),
        typeof(BezelToggleButton),
        new(Brushes.Green));

    /// <summary>Initializes a new instance of the <see cref="BezelToggleButton"/> class.</summary>
    public BezelToggleButton()
    {
        IsEnabledChanged += LayeredButtonOutline.OnIsEnabledChanged;
        Loaded += LayeredButtonOutline.OnLoaded;
    }

    /// <summary>Gets or sets the fill behind the inner border.</summary>
    public Brush MinorBackground1
    {
        get => (Brush)GetValue(MinorBackground1Property);
        set => SetValue(MinorBackground1Property, value);
    }
}
