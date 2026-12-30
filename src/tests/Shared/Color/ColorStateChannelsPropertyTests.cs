// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>ColorStateChannels</c>.</summary>
public sealed class ColorStateChannelsPropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<ColorStateChannels>[] Members =
    [
        StateChanges.Member(
            static (ColorStateChannels state, double value) => state with { RgbR = value },
            static state => state.RgbR,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (ColorStateChannels state, double value) => state with { RgbG = value },
            static state => state.RgbG,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (ColorStateChannels state, double value) => state with { RgbB = value },
            static state => state.RgbB,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (ColorStateChannels state, double value) => state with { HsvH = value },
            static state => state.HsvH,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (ColorStateChannels state, double value) => state with { HsvS = value },
            static state => state.HsvS,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (ColorStateChannels state, double value) => state with { HsvV = value },
            static state => state.HsvV,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (ColorStateChannels state, double value) => state with { HslH = value },
            static state => state.HslH,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (ColorStateChannels state, double value) => state with { HslS = value },
            static state => state.HslS,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (ColorStateChannels state, double value) => state with { HslL = value },
            static state => state.HslL,
            [0D, 1D, double.NaN, double.MaxValue]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(ColorStateChannels), Members)).ThrowsNothing();
}
