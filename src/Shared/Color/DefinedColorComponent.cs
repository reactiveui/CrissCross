// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Keeps a stored hue or saturation when a converted color does not define one, such as the hue of a gray.</summary>
internal static class DefinedColorComponent
{
    /// <summary>The value a color conversion gives for a component that the color does not define.</summary>
    internal const double Undefined = -1D;

    /// <summary>Chooses between a converted component and the stored one.</summary>
    /// <param name="converted">The component the conversion gave, or <see cref="Undefined"/>.</param>
    /// <param name="stored">The stored component.</param>
    /// <returns>The converted component when the color defines it; otherwise, the stored one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double Or(double converted, double stored) => ColorConversions.Or(converted, stored);
}
