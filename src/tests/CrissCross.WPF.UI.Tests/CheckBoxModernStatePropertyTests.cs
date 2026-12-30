// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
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

/// <summary>Property tests for <c>CheckBoxModernState</c>.</summary>
public sealed class CheckBoxModernStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<CheckBoxModernState>[] Members =
    [
        StateChanges.Member(
            static (CheckBoxModernState state, double value) => state with { LastFontSize = value },
            static state => state.LastFontSize,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (CheckBoxModernState state, bool value) => state with { StartedTime = value },
            static state => state.StartedTime,
            [false, true]),
        StateChanges.Member(
            static (CheckBoxModernState state, IDisposable? value) => state with { CommandSubscription = value },
            static state => state.CommandSubscription,
            StateValues.OrNull<IDisposable>([new MemoryStream(), new MemoryStream()])),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(CheckBoxModernState), Members)).ThrowsNothing();
}
