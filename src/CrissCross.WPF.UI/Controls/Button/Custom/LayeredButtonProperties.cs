// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The properties that every layered button adds itself to as an owner, so that each has one identity.</summary>
public static class LayeredButtonProperties
{
    /// <summary>The outer corner radii.</summary>
    public static readonly DependencyProperty CornerRadius1Property = DependencyProperty.RegisterAttached(
        nameof(ILayeredButton.CornerRadius1),
        typeof(CornerRadius),
        typeof(LayeredButtonProperties),
        new(new CornerRadius(LayeredButtonDefaults.OuterCornerRadius)));

    /// <summary>The inner corner radii.</summary>
    public static readonly DependencyProperty CornerRadius2Property = DependencyProperty.RegisterAttached(
        nameof(ILayeredButton.CornerRadius2),
        typeof(CornerRadius),
        typeof(LayeredButtonProperties),
        new(new CornerRadius(LayeredButtonDefaults.InnerCornerRadius)));

    /// <summary>The hover outline thickness.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty = DependencyProperty.RegisterAttached(
        nameof(ILayeredButton.FocusBorderThickness),
        typeof(Thickness),
        typeof(LayeredButtonProperties),
        new(new Thickness(LayeredButtonDefaults.FocusOutline)));

    /// <summary>The focus outline brush.</summary>
    public static readonly DependencyProperty FocusBrushProperty = DependencyProperty.RegisterAttached(
        nameof(ILayeredButton.FocusBrush),
        typeof(Brush),
        typeof(LayeredButtonProperties),
        new(Brushes.Orange));

    /// <summary>The highlight brush.</summary>
    public static readonly DependencyProperty GlareBrushProperty = DependencyProperty.RegisterAttached(
        nameof(ILayeredButton.GlareBrush),
        typeof(Brush),
        typeof(LayeredButtonProperties),
        new(null));

    /// <summary>The inner border brush.</summary>
    public static readonly DependencyProperty MinorBorderBrush1Property = DependencyProperty.RegisterAttached(
        nameof(ILayeredButton.MinorBorderBrush1),
        typeof(Brush),
        typeof(LayeredButtonProperties),
        new(new LinearGradientBrush(SystemColors.ControlDarkDarkColor, SystemColors.ControlDarkDarkColor, 45)));

    /// <summary>The inner border thickness.</summary>
    public static readonly DependencyProperty MinorBorderThickness1Property = DependencyProperty.RegisterAttached(
        nameof(ILayeredButton.MinorBorderThickness1),
        typeof(Thickness),
        typeof(LayeredButtonProperties),
        new(new Thickness(0D)));
}
