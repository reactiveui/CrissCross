// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how the binder groups updates by count.</summary>
public sealed partial class ReactivePlotBinderTests
{
    /// <summary>Verifies a batch window works with no schedulers given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task BatchWindow_WorksWithDefaultSchedulers()
    {
        List<int> delivered = [];
        using var updates = new Signal<ReactivePlotUpdate>();
        var source = ReactivePlotSource.FromUpdates(Series, PlotType.Signal, updates);
        using var connection = new ReactivePlotBinder(new CountingFactory(delivered)).Bind([source], new() { BatchWindow = TimeSpan.FromTicks(1) });
        updates.OnNext(Point(1));
        updates.OnCompleted();

        await Assert.That(delivered.Count).IsEqualTo(1);
    }
}
