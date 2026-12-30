// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Generates colors for the settings of controls.</summary>
internal static class GeneratedColors
{
    /// <summary>Gets opaque colors.</summary>
    internal static Gen<Color> Color { get; } =
        Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => Windows.UI.Color.FromArgb(byte.MaxValue, r, g, b));

    /// <summary>Gets brushes of one opaque color; each must be drawn on the UI thread.</summary>
    internal static Gen<Brush> Brush { get; } = Color.Select(static color => (Brush)new SolidColorBrush(color));
}
