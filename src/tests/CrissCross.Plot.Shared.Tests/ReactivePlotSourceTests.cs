// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="ReactivePlotSource"/>.</summary>
public sealed class ReactivePlotSourceTests
{
    /// <summary>The series name.</summary>
    private const string SeriesName = "Speed";

    /// <summary>The axis of the unnamed item.</summary>
    private const int SecondAxis = 2;

    /// <summary>Verifies that the source and each update carry the shape, and that blank names take the chart type name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProjectUpdates_NumbersAndShapesEveryItem()
    {
        using var items = new Signal<ReactivePlotSource.SourceItem>();
        var updates = new List<ReactivePlotUpdate>();
        var shape = new ReactivePlotSource.SourceShape(PlotType.Scatter, ReactivePlotUpdateKind.Replace, PlotXAxisKind.Ticks);
        var source = ReactivePlotSource.ProjectUpdates(items, shape, static item => item);

        using var subscription = source.Updates.Subscribe(updates.Add);
        items.OnNext(new(SeriesName, 1, [1], [SecondAxis]));
        items.OnNext(new(" ", SecondAxis, null, null));

        await Assert.That(source.PlotType).IsEqualTo(PlotType.Scatter);
        await Assert.That(((ReactivePlotSource)source).XAxisKind).IsEqualTo(PlotXAxisKind.Ticks);
        await Assert.That(updates.Count).IsEqualTo(SecondAxis);
        await Assert.That(updates[0].Key).IsEqualTo(new(SeriesName, 1));
        await Assert.That(updates[0].Kind).IsEqualTo(ReactivePlotUpdateKind.Replace);
        await Assert.That(updates[0].Sequence).IsEqualTo(0L);
        await Assert.That(updates[1].Key).IsEqualTo(new(nameof(PlotType.Scatter), SecondAxis));
        await Assert.That(updates[1].Sequence).IsEqualTo(1L);
        await Assert.That(updates[1].X.Count).IsEqualTo(0);
        await Assert.That(updates[1].Y.Count).IsEqualTo(0);
    }
}
