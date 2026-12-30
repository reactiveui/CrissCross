// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Windows.UI;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Samples opaque colors, greys and the corners of the color cube among them.</summary>
internal static class AnyRgb
{
    /// <summary>A channel that is often at an end.</summary>
    private static readonly Gen<byte> Channel = Gen.OneOf(Gen.OneOf(byte.MinValue, byte.MaxValue), Gen.Byte);

    /// <summary>A color, a quarter of the time a grey.</summary>
    private static readonly Gen<Color> Colors = Gen.OneOf(
        Channel.Select(static grey => Color.FromArgb(byte.MaxValue, grey, grey, grey)),
        Gen.Select(Channel, Channel, Channel, static (red, green, blue) => Color.FromArgb(byte.MaxValue, red, green, blue)));

    /// <summary>Checks a condition for many colors, each with the same color of the base library.</summary>
    /// <param name="holds">The condition.</param>
    /// <returns>True when it always holds; a failure throws.</returns>
    internal static bool Matches(Func<Color, System.Drawing.Color, bool> holds)
    {
        Colors.Sample(color => holds(color, System.Drawing.Color.FromArgb(color.R, color.G, color.B)), iter: 2000);
        return true;
    }
}
