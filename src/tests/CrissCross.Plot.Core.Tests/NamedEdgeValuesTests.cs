// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using static CrissCross.Plot.Core.Tests.SharedShortFormCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>NamedEdgeValues</c>.</summary>
public sealed class NamedEdgeValuesTests
{
    /// <summary>Checks plottables added without a style get the default one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Added_ShortFormsFillInTheStyle()
    {
        using var plot = new Plot();
        var polar = plot.Add.PolarAxis(SharedShortFormCases.Value, Higher, SharedShortFormCases.Count);
        var signal = plot.Add.Signal<double>(SharedShortFormCases.SampleValues, SharedShortFormCases.Value);
        List<NamedEdgeValues> ranges = [new("one", [0, 1])];
        var stacked = plot.Add.StackedRanges(ranges, null);
        var triangle = plot.Add.TriangularAxis(true, false);
        var vertical = plot.Add.VerticalLine(SharedShortFormCases.Value, SharedShortFormCases.Pixels);
        var horizontal = plot.Add.HorizontalLine(SharedShortFormCases.Value, SharedShortFormCases.Pixels);
        var one = plot.Add.BackgroundText("one", Colors.Red);
        var two = plot.Add.BackgroundText("one", "two", Colors.Red);
        var sized = plot.Add.BackgroundText("one", "two", Colors.Red, SharedShortFormCases.MarkerSize);

        await Assert.That(polar.Circles.Count).IsEqualTo(SharedShortFormCases.Count);
        await Assert.That(signal.Data.Period).IsEqualTo(SharedShortFormCases.Value);
        await Assert.That(stacked.Length).IsEqualTo(1);
        await Assert.That(triangle).IsNotNull();
        await Assert.That(vertical.LineWidth).IsEqualTo(SharedShortFormCases.Pixels);
        await Assert.That(horizontal.LineWidth).IsEqualTo(SharedShortFormCases.Pixels);
        await Assert.That(one).IsNotNull();
        await Assert.That(two.Line1.LabelText).IsEqualTo("one");
        await Assert.That(sized.Line1.LabelFontSize).IsEqualTo(SharedShortFormCases.MarkerSize);
        await Assert.That(plot.Add.Bracket(new(0, 0, 1, 1))).IsNotNull();
    }
}
