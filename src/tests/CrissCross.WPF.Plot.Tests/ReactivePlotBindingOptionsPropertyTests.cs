// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.Plot;
#else
using CrissCross.WPF.Plot;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Properties of the binding options.</summary>
public sealed class ReactivePlotBindingOptionsPropertyTests
{
    /// <summary>A binding draws as many series as the source names, and no more than <c>MaxSeriesCount</c>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxSeriesCount_AnyNamesAndLimit_CapsTheSeries() => await Assert.That(static () =>
        Gen.Select(Gen.Int[1, 8], Gen.Int[0, 16], Drawn.Of).Sample(static (limit, names) =>
        {
            RecordingReactivePlotAdapterFactory factory = new();
            using Signal<ReactivePlotUpdate> updates = new();
            var source = ReactivePlotSource.FromUpdates(new("source", 0), PlotType.Signal, updates);
            using var connection = new ReactivePlotBinder(factory).Bind(
                [source],
                new() { UiScheduler = ImmediateScheduler.Instance, MaxSeriesCount = limit });
            for (var i = 0; i < names; i++)
            {
                updates.OnNext(new(
                    new(i.ToString(CultureInfo.InvariantCulture), 0),
                    PlotType.Signal,
                    ReactivePlotUpdateKind.Append,
                    [1],
                    [1],
                    PlotXAxisKind.Numeric,
                    0));
            }

            return factory.CreatedAdapters == Math.Min(names, limit);
        })).ThrowsNothing();
}
