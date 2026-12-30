// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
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

/// <summary>Property tests for <c>PickerControlBaseState</c>.</summary>
public sealed class PickerControlBaseStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<PickerControlBaseState>[] Members =
    [
        StateChanges.Member(
            static (PickerControlBaseState state, Color value) => state with { PreviousColor = value },
            static state => state.PreviousColor,
            [default(Color), Colors.Red]),
        StateChanges.Member(
            static (PickerControlBaseState state, bool value) => state with { IgnoreColorPropertyChange = value },
            static state => state.IgnoreColorPropertyChange,
            [false, true]),
        StateChanges.Member(
            static (PickerControlBaseState state, bool value) => state with { IgnoreColorChange = value },
            static state => state.IgnoreColorChange,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(PickerControlBaseState), Members)).ThrowsNothing();
}
