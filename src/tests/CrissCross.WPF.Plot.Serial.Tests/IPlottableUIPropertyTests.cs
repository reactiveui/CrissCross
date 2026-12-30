// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules every <see cref="IPlottableUI"/> implementation keeps.</summary>
public sealed partial class IPlottableUIPropertyTests
{
    /// <summary>Checks every member keeps its value and disposal can be repeated.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_KeepTheirValues()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Int, Gen.Int[0, ChartGen.Longest], Drawn.Of),
            static input =>
            {
                var (autoScale, manualScale, isFixed, mode, count) = input;
                var isSame = true;
                foreach (var create in Implementations.Values)
                {
                    var series = create(new());
                    var settings = new ChartObjects();
                    series.AutoScale = autoScale;
                    series.ManualScale = manualScale;
                    series.UseFixedNumberOfPoints = isFixed;
                    series.Mode = mode;
                    series.NumberPointsPlotted = count;
                    series.ChartSettings = settings;
                    isSame = isSame
                        && series.AutoScale == autoScale && series.ManualScale == manualScale
                        && series.UseFixedNumberOfPoints == isFixed && series.Mode == mode
                        && series.NumberPointsPlotted == count && ReferenceEquals(series.ChartSettings, settings);
                    series.Dispose();
                    series.Dispose();
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }
}
