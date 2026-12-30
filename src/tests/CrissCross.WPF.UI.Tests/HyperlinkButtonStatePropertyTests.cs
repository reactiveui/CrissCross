// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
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

/// <summary>Property tests for <c>HyperlinkButtonState</c>.</summary>
public sealed class HyperlinkButtonStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<HyperlinkButtonState>[] Members =
    [
        StateChanges.Member(
            static (HyperlinkButtonState state, Action<ProcessStartInfo> value) => state with { Launcher = value },
            static state => state.Launcher,
            new Action<ProcessStartInfo>[] { static _ => { }, static _ => { } }),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(HyperlinkButtonState), Members)).ThrowsNothing();
}
