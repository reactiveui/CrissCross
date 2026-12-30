// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Text</c>.</summary>
public sealed class TextTests
{
    /// <summary>Checks the text stored on a Smith chart is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmithChartLabelText_IsKept()
    {
        var chart = new SmithChartAxis { LabelText = "Impedance" };

        await Assert.That(chart.LabelText).IsEqualTo("Impedance");
    }
}
