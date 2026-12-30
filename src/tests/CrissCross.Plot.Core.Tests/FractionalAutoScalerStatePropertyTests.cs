// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AutoScalers;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="FractionalAutoScalerState"/> through the scaler that changes it.</summary>
public sealed class FractionalAutoScalerStatePropertyTests
{
    /// <summary>The most changes in one run.</summary>
    private const int MostChanges = 8;

    /// <summary>The number of sides a margin is split between.</summary>
    private const int Sides = 2;

    /// <summary>Checks each pair of margins changes without changing the other pair or the default axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetMargins_LeavesTheOtherValuesAlone()
    {
        var fraction = Gen.Double[0, 1];
        var input = Gen.Select(Gen.Select(fraction, fraction, fraction, fraction, Drawn.Of), Gen.Select(Gen.Bool, fraction, Drawn.Of).Array[0, MostChanges], Drawn.Of);

        using var plot = new Plot();
        var checks = PropertyCheck.Holds(input, run =>
        {
            var ((left, right, bottom, top), changes) = run;
            var scaler = new FractionalAutoScaler(left, right, bottom, top) { DefaultAxes = plot.Axes };
            var expected = new FractionalAutoScalerState(left, right, bottom, top, plot.Axes);
            return Array.TrueForAll(changes, change =>
            {
                var (across, total) = change;
                var side = total / Sides;
                if (across)
                {
                    scaler.SetMarginsX(total);
                    expected = expected with { Left = side, Right = side };
                }
                else
                {
                    scaler.SetMarginsY(total);
                    expected = expected with { Bottom = side, Top = side };
                }

                return new FractionalAutoScalerState(scaler.LeftFraction, scaler.RightFraction, scaler.BottomFraction, scaler.TopFraction, scaler.DefaultAxes) == expected;
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
