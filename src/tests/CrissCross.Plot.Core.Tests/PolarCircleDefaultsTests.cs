// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the settings a circle of a polar axis starts with.</summary>
public sealed class PolarCircleDefaultsTests
{
    /// <summary>The degrees in a full turn.</summary>
    private const int FullTurn = 360;

    /// <summary>How solid the line is.</summary>
    private const float Alpha = 0.5F;

    /// <summary>Verifies the starting settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Defaults_AreAThinFaintFullCircle()
    {
        var label = PolarCircleDefaults.CreateLabelStyle();
        var line = PolarCircleDefaults.CreateLineStyle();

        using (Assert.Multiple())
        {
            await Assert.That(PolarCircleDefaults.Sweep.Degrees).IsEqualTo(FullTurn);
            await Assert.That(label.Alignment).IsEqualTo(Alignment.LowerLeft);
            await Assert.That(line.Width).IsEqualTo(1);
            await Assert.That(line.Color).IsEqualTo(Colors.Black.WithAlpha(Alpha));
        }
    }
}
