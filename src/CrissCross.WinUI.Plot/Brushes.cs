// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Media;
using XamlColors = Microsoft.UI.Colors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>
/// The solid brushes the chart views use, under the names WPF and Avalonia give them, so the view code shared with
/// those platforms reads the same here. WinUI has no such class. A brush belongs to the thread that made it, so
/// each call makes a new one.
/// </summary>
internal static class Brushes
{
    /// <summary>Gets a white brush.</summary>
    internal static SolidColorBrush White => new(XamlColors.White);

    /// <summary>Gets a light gray brush.</summary>
    internal static SolidColorBrush LightGray => new(XamlColors.LightGray);

    /// <summary>Gets a gray brush.</summary>
    internal static SolidColorBrush Gray => new(XamlColors.Gray);

    /// <summary>Gets a brush that draws nothing.</summary>
    internal static SolidColorBrush Transparent => new(XamlColors.Transparent);

    /// <summary>Gets an orange red brush, used for error text.</summary>
    internal static SolidColorBrush OrangeRed => new(XamlColors.OrangeRed);

    /// <summary>Gets the brush for a plot color written as a name or as hexadecimal digits.</summary>
    /// <param name="color">The color text.</param>
    /// <returns>The brush.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static SolidColorBrush Of(string? color) => new(ToColor(color));

    /// <summary>Gets the WinUI color for a plot color written as a name or as hexadecimal digits.</summary>
    /// <param name="color">The color text.</param>
    /// <returns>The color, with its channels in the same order.</returns>
    internal static Windows.UI.Color ToColor(string? color)
    {
        var resolved = ColorNames.Resolve(color);
        return Windows.UI.Color.FromArgb(resolved.A, resolved.R, resolved.G, resolved.B);
    }

    /// <summary>Writes a WinUI color as the hexadecimal text a plot color is stored as.</summary>
    /// <param name="color">The color.</param>
    /// <returns>The text.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ToHex(Windows.UI.Color color) => new Color(color.R, color.G, color.B, color.A).ToHex();
}
