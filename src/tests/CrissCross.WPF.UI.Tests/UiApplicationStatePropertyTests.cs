// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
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

/// <summary>Property tests for <c>UiApplicationState</c>.</summary>
public sealed class UiApplicationStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<UiApplicationState>[] Members =
    [
        StateChanges.Member(
            static (UiApplicationState state, Window? value) => state with { MainWindow = value },
            static state => state.MainWindow,
            StateValues.OrNull(StateValues.Instances<Window>())),
        StateChanges.Member(
            static (UiApplicationState state, ResourceDictionary? value) => state with { Resources = value },
            static state => state.Resources,
            StateValues.OrNull(StateValues.Instances<ResourceDictionary>())),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(UiApplicationState), Members)).ThrowsNothing();
}
