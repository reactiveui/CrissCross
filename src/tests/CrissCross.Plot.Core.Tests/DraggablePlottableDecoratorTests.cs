// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>DraggablePlottableDecorator</c>.</summary>
public sealed class DraggablePlottableDecoratorTests
{
    /// <summary>Checks a drag moves every kind of plottable by the distance the mouse moved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drags_MoveByTheMouseDistance()
    {
        using var plot = new Plot();
        using Image image = new(1, 1);
        IPlottable[] plottables =
        [
            plot.Add.Signal(PlottableDecoratorCases.SampleValues),
            plot.Add.SignalXY(PlottableDecoratorCases.SampleValues, PlottableDecoratorCases.SampleValues),
            plot.Add.Scatter(PlottableDecoratorCases.SampleValues, PlottableDecoratorCases.SampleValues),
            plot.Add.DataLogger(),
            plot.Add.DataStreamer(1),
            plot.Add.Arrow(0, 0, 1, 1),
            plot.Add.Ellipse(0, 0, 1, 1),
            plot.Add.ImageMarker(Coordinates.Origin, image),
            plot.Add.Marker(0, 0),
            plot.Add.Text("text", 0, 0),
        ];
        ((DataLogger)plottables[PlottableDecoratorCases.Distance]).Add(0, 0);
        foreach (var plottable in plottables)
        {
            using DraggablePlottableDecorator decorator = new(plottable);
            var before = plottable.GetAxisLimits();
            decorator.StartDrag(new(1, 1));
            decorator.DragTo(new(0, 0));
            decorator.DragTo(new(1 + PlottableDecoratorCases.Distance, 1 - PlottableDecoratorCases.Distance));
            var after = plottable.GetAxisLimits();

            await Assert.That(after).IsEqualTo(before.WithPan(PlottableDecoratorCases.Distance, -PlottableDecoratorCases.Distance)).Because(plottable.ToString()!);
            decorator.StartDrag(Coordinates.Origin);
            decorator.DragTo(new(-PlottableDecoratorCases.Distance, PlottableDecoratorCases.Distance));
            await Assert.That(plottable.GetAxisLimits()).IsEqualTo(before);
        }

        await Assert.That(() => new DraggablePlottableDecorator(plot.Add.HorizontalLine(0))).Throws<ArgumentOutOfRangeException>();
    }
}
