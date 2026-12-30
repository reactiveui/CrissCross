// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Checks a percentage adjustment of a color and builds the adjusted color.</summary>
internal static class AdjustedColor
{
    /// <summary>Builds a color from whole-number channels.</summary>
    /// <param name="alpha">The opacity.</param>
    /// <param name="rgb">The red, green and blue channels. Values outside 0 to 255 use the nearest limit.</param>
    /// <returns>The color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color From(byte alpha, in RgbReading rgb) =>
        Color.FromArgb(alpha, ToByte(rgb.R), ToByte(rgb.G), ToByte(rgb.B));

    /// <summary>Limits a channel to a byte.</summary>
    /// <param name="value">The channel.</param>
    /// <returns>The nearest byte.</returns>
    private static byte ToByte(int value) => (byte)Math.Min(byte.MaxValue, Math.Max(0, value));
}
