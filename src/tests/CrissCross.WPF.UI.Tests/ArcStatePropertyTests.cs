// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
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

/// <summary>Property tests for <c>ArcState</c>.</summary>
public sealed class ArcStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<ArcState>[] Members =
    [
        StateChanges.Member(
            static (ArcState state, Viewbox? value) => state with { RootLayout = value },
            static state => state.RootLayout,
            StateValues.OrNull(StateValues.Instances<Viewbox>())),
        StateChanges.Member(
            static (ArcState state, bool value) => state with { IsLargeArc = value },
            static state => state.IsLargeArc,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(ArcState), Members)).ThrowsNothing();
}
