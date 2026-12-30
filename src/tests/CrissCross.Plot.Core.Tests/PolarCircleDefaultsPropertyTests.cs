// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks each circle gets settings of its own.</summary>
public sealed partial class PolarCircleDefaultsPropertyTests
{
    /// <summary>Verifies changing one circle's settings leaves the next one's as they started.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Styles_AreNotShared()
    {
        var checks = PropertyCheck.Holds(Gen.Int[2, 100], static width =>
        {
            var label = PolarCircleDefaults.CreateLabelStyle();
            var line = PolarCircleDefaults.CreateLineStyle();
            label.OffsetX = width;
            line.Width = width;

            return PolarCircleDefaults.CreateLabelStyle().OffsetX.CompareTo(width) != 0
                ? PolarCircleDefaults.CreateLineStyle().Width.CompareTo(1) == 0
                : width == 1 + 1 + 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
