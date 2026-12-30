// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The three components of a color in one color space, in the order the space names them.</summary>
/// <param name="First">Red, or hue.</param>
/// <param name="Second">Green, or saturation.</param>
/// <param name="Third">Blue, or value, or lightness.</param>
internal readonly record struct ColorTriple(double First, double Second, double Third);
