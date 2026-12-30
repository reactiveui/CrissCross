// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Bracket</c>.</summary>
public sealed class BracketTests
{
    /// <summary>Checks a bracket whose ends meet has no direction, yet is scaled to and drawn on either side.</summary>
    /// <param name="counterClockwise">Whether the label goes on the counter-clockwise side.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task EndsAtOnePoint_AreScaledToAndDrawn(bool counterClockwise)
    {
        const int Place = 3;
        using var plot = new Plot();
        var bracket = plot.Add.Bracket(Place, Place, Place, Place);
        bracket.Text = "width";
        bracket.LabelCounterClockwise = counterClockwise;
        plot.Axes.SetLimits(-BracketAndTriangleCases.Maximum, BracketAndTriangleCases.Maximum, -BracketAndTriangleCases.Maximum, BracketAndTriangleCases.Maximum);

        AxisLimits expected = new(Place, Place, Place, Place);

        var limits = bracket.GetAxisLimits();
        var picture = plot.GetImage(BracketAndTriangleCases.Size, BracketAndTriangleCases.Size).GetImageBytes();

        await Assert.That(limits).IsEqualTo(expected);
        await Assert.That(picture.Length).IsGreaterThan(0);
    }
}
