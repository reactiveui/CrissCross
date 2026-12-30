// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the settings the standard axes start with.</summary>
public sealed class AxisDefaultsTests
{
    /// <summary>A quarter turn, in degrees.</summary>
    private const int QuarterTurn = 90;

    /// <summary>Verifies the labels of the side axes are turned away from each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelRotations_AreQuarterTurns()
    {
        using (Assert.Multiple())
        {
            await Assert.That(AxisDefaults.LeftLabelRotation).IsEqualTo(-QuarterTurn);
            await Assert.That(AxisDefaults.RightLabelRotation).IsEqualTo(QuarterTurn);
        }
    }

    /// <summary>Verifies a minor tick is shorter than a major one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorTicks_AreShorterThanMajor() =>
        await Assert.That(AxisDefaults.CreateMinorTickStyle().Length).IsLessThan(AxisDefaults.CreateMajorTickStyle().Length);
}
