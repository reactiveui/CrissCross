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

/// <summary>The components of the three color models.</summary>
/// <param name="RgbR">The RGB R channel.</param>
/// <param name="RgbG">The RGB G channel.</param>
/// <param name="RgbB">The RGB B channel.</param>
/// <param name="HsvH">The HSV H channel.</param>
/// <param name="HsvS">The HSV S channel.</param>
/// <param name="HsvV">The HSV V channel.</param>
/// <param name="HslH">The HSL H channel.</param>
/// <param name="HslS">The HSL S channel.</param>
/// <param name="HslL">The HSL L channel.</param>
internal readonly record struct ColorStateChannels(
    double RgbR,
    double RgbG,
    double RgbB,
    double HsvH,
    double HsvS,
    double HsvV,
    double HslH,
    double HslS,
    double HslL);
