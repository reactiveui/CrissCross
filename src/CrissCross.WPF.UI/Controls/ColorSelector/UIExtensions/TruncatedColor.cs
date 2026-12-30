// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>Builds a color from components from 0 to 1 by cutting each one down to its byte.</summary>
internal static class TruncatedColor
{
    /// <summary>Builds a color.</summary>
    /// <param name="alpha">The opacity from 0 to 1.</param>
    /// <param name="rgb">The red, green and blue components from 0 to 1.</param>
    /// <returns>The color, with the fraction of each channel dropped.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color From(double alpha, ColorTriple rgb) => Color.FromArgb(
        (byte)(alpha * byte.MaxValue),
        (byte)(rgb.First * byte.MaxValue),
        (byte)(rgb.Second * byte.MaxValue),
        (byte)(rgb.Third * byte.MaxValue));
}
