// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Property tests for <c>DynamicScrollViewerState</c>.</summary>
public sealed class DynamicScrollViewerStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<DynamicScrollViewerState>[] Members =
    [
        StateChanges.Member(
            static (DynamicScrollViewerState state, double value) => state with { MinimalChange = value },
            static state => state.MinimalChange,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (DynamicScrollViewerState state, int value) => state with { Timeout = value },
            static state => state.Timeout,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (DynamicScrollViewerState state, bool value) => state with { ScrollingVertically = value },
            static state => state.ScrollingVertically,
            [false, true]),
        StateChanges.Member(
            static (DynamicScrollViewerState state, bool value) => state with { ScrollingHorizontally = value },
            static state => state.ScrollingHorizontally,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(DynamicScrollViewerState), Members)).ThrowsNothing();
}
