// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Media;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Copies colors between a WPF color and the components a picker edits.</summary>
internal static class PickerColorCopy
{
    /// <summary>Builds the WPF color of a picker color.</summary>
    /// <param name="color">The picker color, with components from 0 to 255.</param>
    /// <returns>The color, with each channel rounded to the nearest byte.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color ToColor(NotifyableColor color) =>
        Color.FromArgb(
            NumberLimits.ToChannel(color.A),
            NumberLimits.ToChannel(color.RGB_R),
            NumberLimits.ToChannel(color.RGB_G),
            NumberLimits.ToChannel(color.RGB_B));

    /// <summary>Sets the opacity and the red, green and blue components of a picker color.</summary>
    /// <param name="color">The color to copy.</param>
    /// <param name="target">The picker color to change.</param>
    internal static void Copy(Color color, NotifyableColor target)
    {
        target.A = color.A;
        target.RGB_R = color.R;
        target.RGB_G = color.G;
        target.RGB_B = color.B;
    }
}
