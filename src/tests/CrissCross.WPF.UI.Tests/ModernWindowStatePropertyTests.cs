// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media.Animation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>ModernWindowState</c>.</summary>
public sealed class ModernWindowStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<ModernWindowState>[] Members =
    [
        StateChanges.Member(
            static (ModernWindowState state, System.Windows.Controls.Grid? value) => state with { AppBar = value },
            static state => state.AppBar,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.Grid>())),
        StateChanges.Member(
            static (ModernWindowState state, Storyboard? value) => state with { BackgroundAnimation = value },
            static state => state.BackgroundAnimation,
            StateValues.OrNull(StateValues.Instances<Storyboard>())),
        StateChanges.Member(
            static (ModernWindowState state, Storyboard? value) => state with { Hide = value },
            static state => state.Hide,
            StateValues.OrNull(StateValues.Instances<Storyboard>())),
        StateChanges.Member(
            static (ModernWindowState state, Storyboard? value) => state with { Show = value },
            static state => state.Show,
            StateValues.OrNull(StateValues.Instances<Storyboard>())),
        StateChanges.Member(
            static (ModernWindowState state, bool value) => state with { AppBarVisible = value },
            static state => state.AppBarVisible,
            [false, true]),
        StateChanges.Member(
            static (ModernWindowState state, bool value) => state with { MouseIsOverAppBar = value },
            static state => state.MouseIsOverAppBar,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(ModernWindowState), Members)).ThrowsNothing();
}
