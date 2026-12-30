// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="RadialGaugeState"/> through the gauges that change it.</summary>
public sealed class RadialGaugeStatePropertyTests
{
    /// <summary>The number of gauges.</summary>
    private const int Gauges = 3;

    /// <summary>The most changes in one run.</summary>
    private const int MostChanges = 8;

    /// <summary>Checks new values leave the names alone and new names leave the values alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_LeaveTheOtherValueAlone()
    {
        var values = Gen.Int[0, 99].Array[Gauges];

        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, values, Drawn.Of).Array[1, MostChanges], static run =>
        {
            var gauge = new RadialGaugePlot(new double[Gauges], new Color[Gauges]);
            var expected = new RadialGaugeState(gauge.Levels, null);
            return Array.TrueForAll(run, change =>
            {
                var (names, numbers) = change;
                if (names)
                {
                    var labels = Array.ConvertAll(numbers, static number => $"{number}");
                    gauge.SetLabels(labels);
                    expected = expected with { Labels = labels };
                }
                else
                {
                    var levels = Array.ConvertAll(numbers, static number => (double)number);
                    gauge.Update(levels);
                    expected = expected with { Levels = levels };
                }

                return new RadialGaugeState(gauge.Levels, gauge.Labels) == expected;
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
