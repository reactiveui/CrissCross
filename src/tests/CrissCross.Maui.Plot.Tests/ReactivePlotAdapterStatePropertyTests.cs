// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ReactivePlotAdapterState"/> and <see cref="ReactivePlotAdapterFactoryState"/>.</summary>
public sealed partial class ReactivePlotAdapterStatePropertyTests
{
    /// <summary>The number that names a change of the settings flag, and its place in the model.</summary>
    private const int SettingsValue = 0;

    /// <summary>The number that names a change of the snapshot flag.</summary>
    private const int SnapshotValue = 1;

    /// <summary>The number that names a change of the axis flag.</summary>
    private const int AxisValue = 2;

    /// <summary>The number that names a change of the applying flag.</summary>
    private const int ApplyingValue = 3;

    /// <summary>The number that names a change of the flag that keeps the oldest points.</summary>
    private const int OldestValue = 4;

    /// <summary>The number of values a change can set.</summary>
    private const int Values = 6;

    /// <summary>The largest number of changes.</summary>
    private const int Changes = 20;

    /// <summary>Checks any run of changes leaves each value as the last change that set it, as a plain model does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task With_ChangesOnlyTheNamedValue()
    {
        var checkedValues = 0;
        Gen.Select(Gen.Int[0, Values - 1], Gen.Bool, Gen.Enum<PlotXAxisKind>(), Drawn.Of).Array[0, Changes].Sample(changes =>
        {
            var state = default(ReactivePlotAdapterState);
            var flags = new bool[Values - 1];
            var kind = default(PlotXAxisKind);
            foreach (var (value, flag, axisKind) in changes)
            {
                state = Change(state, value, flag, axisKind);
                if (value < flags.Length)
                {
                    flags[value] = flag;
                }
                else
                {
                    kind = axisKind;
                }
            }

            checkedValues = Values;
            return state.SettingsInitialized == flags[SettingsValue]
                && state.IncomingSnapshot == flags[SnapshotValue]
                && state.AxisAssigned == flags[AxisValue]
                && state.ApplyingSettings == flags[ApplyingValue]
                && state.KeepsOldestPoints == flags[OldestValue]
                && state.LastXAxisKind == kind
                && state is { Ui: null, SnapshotPlottable: null, SignalXAxisKind: null };
        });

        await Assert.That(checkedValues).IsEqualTo(Values);
    }

    /// <summary>Changes one value of a state.</summary>
    /// <param name="state">The state.</param>
    /// <param name="value">Which value to change.</param>
    /// <param name="flag">The new flag.</param>
    /// <param name="kind">The new X-axis kind.</param>
    /// <returns>The changed state.</returns>
    private static ReactivePlotAdapterState Change(in ReactivePlotAdapterState state, int value, bool flag, PlotXAxisKind kind) =>
        value switch
        {
            SettingsValue => state with { SettingsInitialized = flag },
            SnapshotValue => state with { IncomingSnapshot = flag },
            AxisValue => state with { AxisAssigned = flag },
            ApplyingValue => state with { ApplyingSettings = flag },
            OldestValue => state with { KeepsOldestPoints = flag },
            _ => state with { LastXAxisKind = kind },
        };
}
