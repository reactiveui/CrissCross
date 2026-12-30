// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks that a binding draws no more series than its limit, whatever names a source sends.</summary>
public sealed partial class ReactivePlotBinderTests
{
    /// <summary>The series limit when none is given.</summary>
    private const int DefaultLimit = 1024;

    /// <summary>The names sent in the example, more than the default limit.</summary>
    private const int ManyNames = 1500;

    /// <summary>Verifies the default limit holds for a source that names a new series in every update.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultOptions_StopCreatingSeriesAtTheLimit()
    {
        List<string> applied = [];
        var factory = new RecordingFactory(applied);
        using var updates = new Signal<ReactivePlotUpdate>();
        var source = ReactivePlotSource.FromUpdates(new("source", 0), PlotType.Signal, updates);
        using var connection = new ReactivePlotBinder(factory).Bind([source], new() { UiScheduler = ImmediateScheduler.Instance });
        for (var i = 0; i < ManyNames; i++)
        {
            updates.OnNext(Point(i, true));
        }

        await Assert.That(factory.Created).IsEqualTo(DefaultLimit);
        await Assert.That(connection.CurrentState).IsEqualTo(ReactivePlotConnectionState.Faulted);
    }
}
