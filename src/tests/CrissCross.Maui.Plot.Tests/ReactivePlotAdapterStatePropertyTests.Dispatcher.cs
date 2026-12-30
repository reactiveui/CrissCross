// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ReactivePlotAdapterState"/> and <see cref="ReactivePlotAdapterFactoryState"/>.</summary>
public sealed partial class ReactivePlotAdapterStatePropertyTests
{
    /// <summary>The largest number of series a factory creates, enough to use every color more than once.</summary>
    private const int Series = 20;

    /// <summary>The number of default colors.</summary>
    private const int Colors = 8;

    /// <summary>Checks a factory gives its series the default colors in turn and starts over after the last one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_TakesTheColorsInTurn() =>
        await Assert.That(static () => Gen.Int[Colors + 1, Series].Sample(
            static count =>
            {
                using var chart = new LiveChartViewModel(null);
                var factory = new MauiReactivePlotAdapterFactory(chart);
                var colors = new string[count];
                var adapters = new IReactivePlotAdapter[count];
                for (var i = 0; i < count; i++)
                {
                    adapters[i] = factory.Create(new(PlotGenerators.Series, i), PlotType.Line);

                    // The settings list does not keep the order they were added in.
                    foreach (var settings in chart.SeriesSettings)
                    {
                        colors[i] = settings.Key == adapters[i].Key ? settings.Color : colors[i];
                    }
                }

                foreach (var adapter in adapters)
                {
                    adapter.Dispose();
                }

                for (var i = Colors; i < count; i++)
                {
                    if (colors[i] != colors[i - Colors])
                    {
                        return false;
                    }
                }

                return new HashSet<string>(colors, StringComparer.Ordinal).Count == Colors;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();
}
