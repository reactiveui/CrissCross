// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media.Imaging;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>SquareSliderState</c>.</summary>
public sealed class SquareSliderStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<SquareSliderState>[] Members =
    [
        StateChanges.Member(
            static (SquareSliderState state, double value) => state with { RangeX = value },
            static state => state.RangeX,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (SquareSliderState state, double value) => state with { RangeY = value },
            static state => state.RangeY,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (SquareSliderState state, WriteableBitmap? value) => state with { GradientBitmap = value },
            static state => state.GradientBitmap,
            StateValues.OrNull(StateValues.Instances<WriteableBitmap>())),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(SquareSliderState), Members)).ThrowsNothing();
}
