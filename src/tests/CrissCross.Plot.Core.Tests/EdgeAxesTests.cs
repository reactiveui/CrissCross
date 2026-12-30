// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests finding the axis on an edge of a plot.</summary>
public sealed class EdgeAxesTests
{
    /// <summary>The message of the failure.</summary>
    private const string Missing = "No axis there.";

    /// <summary>Verifies the first axis on the edge is found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task First_TwoAxesOnAnEdge_GivesTheFirst()
    {
        using var plot = new Plot();
        var added = plot.Axes.AddLeftAxis();

        var found = EdgeAxes.First(plot.Axes.YAxes, Edge.Left, Missing);

        using (Assert.Multiple())
        {
            await Assert.That(found).IsSameReferenceAs(plot.Axes.YAxes[0]);
            await Assert.That(found).IsNotSameReferenceAs(added);
        }
    }

    /// <summary>Verifies an edge without an axis is reported with the given message.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task First_NoAxisOnTheEdge_ReportsTheMessage()
    {
        using var plot = new Plot();

        await Assert.That(() => EdgeAxes.First(plot.Axes.YAxes, Edge.Top, Missing))
            .Throws<InvalidOperationException>()
            .WithMessage(Missing);
    }
}
