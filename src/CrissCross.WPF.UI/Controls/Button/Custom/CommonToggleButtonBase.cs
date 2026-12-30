// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A toggle button with the layered border properties and outline, for your own buttons to derive from.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class CommonToggleButtonBase : System.Windows.Controls.Primitives.ToggleButton, ILayeredButton
{
    /// <summary>Property for <see cref="CornerRadius1"/>.</summary>
    public static readonly DependencyProperty CornerRadius1Property = LayeredButtonProperties.CornerRadius1Property.AddOwner(typeof(CommonToggleButtonBase));

    /// <summary>Property for <see cref="CornerRadius2"/>.</summary>
    public static readonly DependencyProperty CornerRadius2Property = LayeredButtonProperties.CornerRadius2Property.AddOwner(typeof(CommonToggleButtonBase));

    /// <summary>Property for <see cref="FocusBorderThickness"/>.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = LayeredButtonProperties.FocusBorderThicknessProperty.AddOwner(typeof(CommonToggleButtonBase));

    /// <summary>Property for <see cref="FocusBrush"/>.</summary>
    public static readonly DependencyProperty FocusBrushProperty = LayeredButtonProperties.FocusBrushProperty.AddOwner(typeof(CommonToggleButtonBase));

    /// <summary>Property for <see cref="GlareBrush"/>.</summary>
    public static readonly DependencyProperty GlareBrushProperty = LayeredButtonProperties.GlareBrushProperty.AddOwner(typeof(CommonToggleButtonBase));

    /// <summary>Property for <see cref="MinorBorderBrush1"/>.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = LayeredButtonProperties.MinorBorderBrush1Property.AddOwner(typeof(CommonToggleButtonBase));

    /// <summary>Property for <see cref="MinorBorderThickness1"/>.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = LayeredButtonProperties.MinorBorderThickness1Property.AddOwner(typeof(CommonToggleButtonBase));

    /// <summary>Initializes a new instance of the <see cref="CommonToggleButtonBase"/> class.</summary>
    /// <param name="styleName">The name of the button style. The theme resources apply the style itself.</param>
    protected CommonToggleButtonBase(string styleName)
    {
        _ = styleName;
        IsEnabledChanged += LayeredButtonOutline.OnIsEnabledChanged;
        Loaded += LayeredButtonOutline.OnLoaded;
    }
}
