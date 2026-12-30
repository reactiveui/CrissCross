// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks <see cref="ReactivePlotBinder"/> against a plain model of what each series should be sent.</summary>
public sealed partial class ReactivePlotBinderPropertyTests
{
    /// <summary>Checks a binder made without a factory binds only to charts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_WithoutAFactoryNeedsAChart() =>
        await Assert.That(() => Gen.Select(PlotGenerators.Name, PlotGenerators.Value.Array[1, 5], Gen.Bool, Drawn.Of).Sample(
            static (name, values, hasOptions) =>
            {
                var key = new PlotSeriesKey(name, 0);
                var series = new PlotSeriesData(key, IndicatorModels.Positions(values.Length), values);
                var source = ReactivePlotSource.FromStatic(series);
                var binder = new ReactivePlotBinder();
                using var chart = new LiveChartViewModel(null);
                var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance };
                using var connection = hasOptions ? binder.Bind(chart, [source], options) : binder.Bind(chart, [source]);
                PlotTestApp.Drain();
                return chart.SeriesSettings.Count == 1 && connection.CurrentState == ReactivePlotConnectionState.Completed
                    && IsRefused<InvalidOperationException>(() => binder.Bind([source]))
                    && IsRefused<InvalidOperationException>(() => binder.Bind([source], options))
                    && IsRefused<ArgumentNullException>(() => binder.Bind(null!, [source]))
                    && IsRefused<ArgumentNullException>(() => binder.Bind(chart, null!));
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a binding of no sources is complete at once, with or without options.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_OfNoSourcesIsComplete() =>
        await Assert.That(() => Gen.Bool.Sample(
            static hasOptions =>
            {
                var binder = new ReactivePlotBinder(new RecordingReactivePlotAdapterFactory());
                using var connection = hasOptions ? binder.Bind([], ReactivePlotBindingOptions.Default) : binder.Bind([]);
                return connection.IsCompleted && connection.CurrentState == ReactivePlotConnectionState.Completed
                    && IsRefused<ArgumentNullException>(() => binder.Bind(null!));
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks whether a call is refused.</summary>
    /// <typeparam name="T">The exception expected.</typeparam>
    /// <param name="call">The call.</param>
    /// <returns>Whether it throws.</returns>
    private static bool IsRefused<T>(Func<object> call)
        where T : Exception
    {
        try
        {
            _ = call();
            return false;
        }
        catch (T)
        {
            return true;
        }
    }
}
