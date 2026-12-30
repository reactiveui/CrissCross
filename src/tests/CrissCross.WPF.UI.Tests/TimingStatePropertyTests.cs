// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media.Animation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>TimingState</c>.</summary>
public sealed class TimingStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<TimingState>[] Members =
    [
        StateChanges.Member(
            static (TimingState state, TimeSpan value) => state with { Elapsed = value },
            static state => state.Elapsed,
            [default(TimeSpan), TimeSpan.MaxValue]),
        StateChanges.Member(
            static (TimingState state, RepeatBehavior value) => state with { RepeatBehavior = value },
            static state => state.RepeatBehavior,
            [default(RepeatBehavior), RepeatBehavior.Forever]),
        StateChanges.Member(
            static (TimingState state, TaskCompletionSource<int>? value) => state with { Pause = value },
            static state => state.Pause,
            StateValues.OrNull(StateValues.Instances<TaskCompletionSource<int>>())),
        StateChanges.Member(
            static (TimingState state, int value) => state with { Current = value },
            static state => state.Current,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (TimingState state, int value) => state with { Count = value },
            static state => state.Count,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (TimingState state, bool value) => state with { IsComplete = value },
            static state => state.IsComplete,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(TimingState), Members)).ThrowsNothing();
}
