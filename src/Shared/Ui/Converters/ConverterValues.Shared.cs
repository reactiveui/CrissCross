// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI;
#endif

/// <summary>The work of the value converters that both libraries declare.</summary>
internal static class ConverterValues
{
    /// <summary>The radii that reach across a circle.</summary>
    private const double RadiiAcross = 2D;

    /// <summary>Gets a thickness that follows the height of an element.</summary>
    /// <param name="value">The height.</param>
    /// <param name="divisor">What the height is divided by.</param>
    /// <param name="fallback">The thickness for a height that is not usable, such as NaN for an automatic height.</param>
    /// <returns>The thickness.</returns>
    internal static double ThicknessForHeight(object? value, double divisor, double fallback) =>
        value is double height && height >= 0D && height <= double.MaxValue ? height / divisor : fallback;

    /// <summary>Gets the width across a circle.</summary>
    /// <param name="radius">The radius, a number.</param>
    /// <returns>Twice the radius.</returns>
    internal static object Diameter(object? radius) => (double)radius! * RadiiAcross;

    /// <summary>Scales a value by the ratio of the available size to the size it was made for.</summary>
    /// <param name="value">The value.</param>
    /// <param name="available">The available size.</param>
    /// <param name="scale">The size the value was made for.</param>
    /// <returns>The scaled value, or zero when a part is not a number.</returns>
    internal static double Proportion(object? value, object? available, object? scale) =>
        value is double first && available is double second && scale is double third ? first * (second / third) : 0D;

    /// <summary>Makes the transform of a part that is moved and then turned in place.</summary>
    /// <param name="x">The distance to the right.</param>
    /// <param name="y">The distance down.</param>
    /// <returns>A rotation followed by a move.</returns>
    internal static TransformGroup Turnable(double x, double y)
    {
        var group = new TransformGroup();
        group.Children.Add(new RotateTransform());
        group.Children.Add(new TranslateTransform { X = x, Y = y });
        return group;
    }

    /// <summary>Gets whether the back button of a navigation view takes space.</summary>
    /// <param name="value">The setting of the view.</param>
    /// <returns>Collapsed when the button is collapsed or the value is not the setting.</returns>
    internal static Visibility BackButtonVisibility(object? value) =>
        value is NavigationViewBackButtonVisible setting && setting != NavigationViewBackButtonVisible.Collapsed
            ? Visibility.Visible
            : Visibility.Collapsed;

    /// <summary>Gets the color of a brush or a color.</summary>
    /// <param name="value">A solid brush or a color.</param>
    /// <returns>The color, or red.</returns>
    internal static object ColorOf(object? value)
    {
        if (value is SolidColorBrush brush)
        {
            return brush.Color;
        }

        return value is Color ? value : Colors.Red;
    }

    /// <summary>Gets a brush for a brush or a color.</summary>
    /// <param name="value">A solid brush or a color.</param>
    /// <returns>The brush, red for any other value.</returns>
    internal static SolidColorBrush BrushOf(object? value) =>
        value as SolidColorBrush ?? new SolidColorBrush(value is Color color ? color : Colors.Red);

    /// <summary>Gets how text lines up beside something docked to a side.</summary>
    /// <param name="value">The side.</param>
    /// <returns>Left, right or center; left for any other value.</returns>
    internal static TextAlignment AlignmentOf(object? value) =>
        value is Dock dock
            ? dock switch
            {
                Dock.Right => TextAlignment.Right,
                Dock.Top or Dock.Bottom => TextAlignment.Center,
                _ => TextAlignment.Left,
            }
            : TextAlignment.Left;
}
