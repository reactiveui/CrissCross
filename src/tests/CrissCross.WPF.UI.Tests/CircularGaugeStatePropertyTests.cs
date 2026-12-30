// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Shapes;
using System.Windows.Threading;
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

/// <summary>Property tests for <c>CircularGaugeState</c>.</summary>
public sealed class CircularGaugeStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<CircularGaugeState>[] Members =
    [
        StateChanges.Member(
            static (CircularGaugeState state, double value) => state with { Arcradius1 = value },
            static state => state.Arcradius1,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (CircularGaugeState state, double value) => state with { Arcradius2 = value },
            static state => state.Arcradius2,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (CircularGaugeState state, DispatcherTimer? value) => state with { DetectionTimer = value },
            static state => state.DetectionTimer,
            StateValues.OrNull(StateValues.Instances<DispatcherTimer>())),
        StateChanges.Member(
            static (CircularGaugeState state, Ellipse? value) => state with { LightIndicator = value },
            static state => state.LightIndicator,
            StateValues.OrNull(StateValues.Instances<Ellipse>())),
        StateChanges.Member(
            static (CircularGaugeState state, double value) => state with { OldcurrRealworldunit = value },
            static state => state.OldcurrRealworldunit,
            [0D, 1D, double.NaN, double.MaxValue]),
        StateChanges.Member(
            static (CircularGaugeState state, Path? value) => state with { Pointer = value },
            static state => state.Pointer,
            StateValues.OrNull(StateValues.Instances<Path>())),
        StateChanges.Member(
            static (CircularGaugeState state, Ellipse? value) => state with { PointerCap = value },
            static state => state.PointerCap,
            StateValues.OrNull(StateValues.Instances<Ellipse>())),
        StateChanges.Member(
            static (CircularGaugeState state, Path? value) => state with { RangeIndicator1 = value },
            static state => state.RangeIndicator1,
            StateValues.OrNull(StateValues.Instances<Path>())),
        StateChanges.Member(
            static (CircularGaugeState state, Path? value) => state with { RangeIndicator2 = value },
            static state => state.RangeIndicator2,
            StateValues.OrNull(StateValues.Instances<Path>())),
        StateChanges.Member(
            static (CircularGaugeState state, Path? value) => state with { RangeIndicator3 = value },
            static state => state.RangeIndicator3,
            StateValues.OrNull(StateValues.Instances<Path>())),
        StateChanges.Member(
            static (CircularGaugeState state, System.Windows.Controls.Grid? value) => state with { RootGrid = value },
            static state => state.RootGrid,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.Grid>())),
        StateChanges.Member(
            static (CircularGaugeState state, int value) => state with { UnchangedPolls = value },
            static state => state.UnchangedPolls,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (CircularGaugeState state, int value) => state with { NumberOfMinorpoints = value },
            static state => state.NumberOfMinorpoints,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (CircularGaugeState state, int value) => state with { NumberOfpoints = value },
            static state => state.NumberOfpoints,
            [0, 1, int.MaxValue]),
        StateChanges.Member(
            static (CircularGaugeState state, bool value) => state with { ValueChanged = value },
            static state => state.ValueChanged,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(CircularGaugeState), Members)).ThrowsNothing();
}
