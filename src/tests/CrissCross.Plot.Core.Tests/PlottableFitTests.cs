// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests finding the limits of some of the items on a plot.</summary>
public sealed class PlottableFitTests
{
    /// <summary>The place of the first marker on both axes.</summary>
    private const int First = 1;

    /// <summary>The place of the second marker on both axes.</summary>
    private const int Second = 3;

    /// <summary>The place of the markers that are not asked about.</summary>
    private const int Distant = 100;

    /// <summary>Verifies an empty choice has no limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGetLimits_NothingChosen_Fails()
    {
        using var plot = new Plot();

        var found = PlottableFit.TryGetLimits(plot.Axes, plot.PlottableList, [], out var limits);

        using (Assert.Multiple())
        {
            await Assert.That(found).IsFalse();
            await Assert.That(limits).IsEqualTo(default(AxisLimits));
        }
    }

    /// <summary>Verifies the limits cover the chosen items on the plot and no others.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGetLimits_SomeChosen_CoversThoseOnThePlot()
    {
        using var plot = new Plot();
        using var other = new Plot();
        var first = plot.Add.Marker(First, First);
        var second = plot.Add.Marker(Second, Second);
        _ = plot.Add.Marker(Distant, Distant);
        var elsewhere = other.Add.Marker(-Distant, -Distant);

        var found = PlottableFit.TryGetLimits(plot.Axes, plot.PlottableList, [first, second, elsewhere], out var limits);

        using (Assert.Multiple())
        {
            await Assert.That(found).IsTrue();
            await Assert.That(limits).IsEqualTo(new(First, Second, First, Second));
        }
    }
}
