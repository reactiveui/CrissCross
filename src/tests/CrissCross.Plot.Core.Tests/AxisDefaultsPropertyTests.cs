// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks each axis gets settings of its own.</summary>
public sealed partial class AxisDefaultsPropertyTests
{
    /// <summary>Verifies a label keeps its rotation and each style is new.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateStyles_AreNewEachTime()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-360, 360], static rotation =>
        {
            var label = AxisDefaults.CreateLabelStyle(rotation);

            return label.Rotation.CompareTo(rotation) == 0
                && !ReferenceEquals(label, AxisDefaults.CreateLabelStyle(rotation))
                && !ReferenceEquals(AxisDefaults.CreateTickLabelStyle(), AxisDefaults.CreateTickLabelStyle())
                && !ReferenceEquals(AxisDefaults.CreateFrameLineStyle(), AxisDefaults.CreateFrameLineStyle());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
