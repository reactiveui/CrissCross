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

/// <summary>Property tests for <c>SplitButtonState</c>.</summary>
public sealed class SplitButtonStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<SplitButtonState>[] Members =
    [
        StateChanges.Member(
            static (SplitButtonState state, ContextMenu? value) => state with { ContextMenu = value },
            static state => state.ContextMenu,
            StateValues.OrNull(StateValues.Instances<ContextMenu>())),
        StateChanges.Member(
            static (SplitButtonState state, System.Windows.Controls.Primitives.ToggleButton? value) => state with { SplitButtonToggleButton = value },
            static state => state.SplitButtonToggleButton,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.Primitives.ToggleButton>())),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(SplitButtonState), Members)).ThrowsNothing();
}
