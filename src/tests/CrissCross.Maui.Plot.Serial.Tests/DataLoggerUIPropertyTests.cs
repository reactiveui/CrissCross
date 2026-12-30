// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="DataLoggerUI"/>.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed partial class DataLoggerUIPropertyTests
{
    /// <summary>Checks a series keeps no more points than its own maximum, or else the shared default, allows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMaximum_IsHonoured()
    {
        var original = ReactivePlotBindingOptions.Default;
        var held = true;
        try
        {
            Gen.Select(Gen.Int[-1, BatchCount].Nullable(), Gen.Int[-1, BatchCount], Gen.Int[1, BatchCount].Array[1, BatchCount], Drawn.Of).Sample(
                (own, shared, sizes) =>
                {
                    ReactivePlotBindingOptions.Default = original with { MaximumLoggedPoints = shared };
                    using var data = new Signal<CappedSeriesValues>();
                    using var plot = new PlotControl();
                    using var series = new DataLoggerUI(plot, data, PlotGenerators.Hex) { MaximumLoggedPoints = own };
                    var sent = 0;
                    foreach (var size in sizes)
                    {
                        data.OnNext(new(PlotGenerators.Series, new double[size], 0, int.MaxValue));
                        sent = Math.Min(sent + size, Math.Max(1, own ?? shared));
                        held &= series.PlotLine!.Data.Coordinates.Count == sent;
                    }
                },
                iter: PlotGenerators.ChartIterations,
                threads: 1);
        }
        finally
        {
            ReactivePlotBindingOptions.Default = original;
        }

        await Assert.That(held).IsTrue();
    }
}
