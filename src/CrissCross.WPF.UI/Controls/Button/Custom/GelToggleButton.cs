// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A toggle button drawn with a glossy gel finish.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class GelToggleButton : System.Windows.Controls.Primitives.ToggleButton, ILayeredButton
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = LayeredButtonProperties.CornerRadius1Property.AddOwner(typeof(GelToggleButton));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = LayeredButtonProperties.CornerRadius2Property.AddOwner(typeof(GelToggleButton));

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = LayeredButtonProperties.FocusBorderThicknessProperty.AddOwner(typeof(GelToggleButton));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty = LayeredButtonProperties.FocusBrushProperty.AddOwner(typeof(GelToggleButton));

    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly DependencyProperty GlareBrushProperty = LayeredButtonProperties.GlareBrushProperty.AddOwner(typeof(GelToggleButton));

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = LayeredButtonProperties.MinorBorderBrush1Property.AddOwner(typeof(GelToggleButton));

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = LayeredButtonProperties.MinorBorderThickness1Property.AddOwner(typeof(GelToggleButton));

    /// <summary>Initializes a new instance of the <see cref="GelToggleButton"/> class.</summary>
    public GelToggleButton()
    {
        IsEnabledChanged += LayeredButtonOutline.OnIsEnabledChanged;
        Loaded += LayeredButtonOutline.OnLoaded;
    }
}
