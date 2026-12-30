// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>AnimatorState</c>.</summary>
public sealed class AnimatorStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<AnimatorState>[] Members =
    [
        StateChanges.Member(
            static (AnimatorState state, CancellationTokenSource? value) => state with { CancellationTokenSource = value },
            static state => state.CancellationTokenSource,
            StateValues.OrNull(StateValues.Instances<CancellationTokenSource>())),
        StateChanges.Member(
            static (AnimatorState state, GifFrame? value) => state with { PreviousFrame = value },
            static state => state.PreviousFrame,
            StateValues.OrNull(StateValues.Instances<GifFrame>())),
        StateChanges.Member(
            static (AnimatorState state, int value) => state with { PreviousFrameIndex = value },
            static state => state.PreviousFrameIndex,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (AnimatorState state, bool value) => state with { IsStarted = value },
            static state => state.IsStarted,
            [false, true]),
        StateChanges.Member(
            static (AnimatorState state, int value) => state with { CurrentFrameIndex = value },
            static state => state.CurrentFrameIndex,
            [0, 1, int.MaxValue]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(AnimatorState), Members)).ThrowsNothing();
}
