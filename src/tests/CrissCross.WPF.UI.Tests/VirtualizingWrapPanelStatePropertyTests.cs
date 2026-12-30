// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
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

/// <summary>Property tests for <c>VirtualizingWrapPanelState</c>.</summary>
public sealed class VirtualizingWrapPanelStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<VirtualizingWrapPanelState>[] Members =
    [
        StateChanges.Member(
            static (VirtualizingWrapPanelState state, Size value) => state with { ChildSize = value },
            static state => state.ChildSize,
            [default(Size), new Size(1D, 1D)]),
        StateChanges.Member(
            static (VirtualizingWrapPanelState state, int value) => state with { RowCount = value },
            static state => state.RowCount,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (VirtualizingWrapPanelState state, int value) => state with { ItemsPerRowCount = value },
            static state => state.ItemsPerRowCount,
            [0, 1, int.MaxValue]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(VirtualizingWrapPanelState), Members)).ThrowsNothing();
}
