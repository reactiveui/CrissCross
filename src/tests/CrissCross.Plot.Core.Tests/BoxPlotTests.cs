// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the boxes a box plot holds are changed through its methods.</summary>
public sealed class BoxPlotTests
{
    /// <summary>The number of boxes added.</summary>
    private const int Added = 3;

    /// <summary>Checks boxes are added one at a time or together, and all removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Boxes_AreAddedAndCleared()
    {
        Plottables.BoxPlot plot = new();
        Box first = new();
        Box second = new();

        plot.AddBox(first);
        plot.AddBoxes([second, first]);
        var held = plot.Boxes.Count;
        plot.ClearBoxes();

        await Assert.That(held).IsEqualTo(Added);
        await Assert.That(plot.Boxes).IsEmpty();
    }
}
