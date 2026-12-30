// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="DataStreamerState"/> against a plain list of the values given.</summary>
public sealed class DataStreamerStatePropertyTests
{
    /// <summary>The most places in a ring.</summary>
    private const int MostPlaces = 5;

    /// <summary>The most values to give in one run.</summary>
    private const int MostValues = 16;

    /// <summary>Checks the places, the count and the range after every value, from empty and from cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Added_FollowsTheValuesGiven()
    {
        var values = Gen.OneOf(Gen.Double[-1e6, 1e6], Gen.OneOf(Gen.Const(double.NaN), Gen.Const(double.PositiveInfinity), Gen.Const(double.NegativeInfinity)));
        var input = Gen.Select(Gen.Int[1, MostPlaces], values, values.Array[0, MostValues], Drawn.Of);

        var checks = PropertyCheck.Holds(input, static run =>
        {
            var (length, start, given) = run;
            var state = DataStreamerState.Cleared(start);
            var low = double.IsFinite(start) ? start : double.PositiveInfinity;
            var high = double.IsFinite(start) ? start : double.NegativeInfinity;
            for (var count = 0; count < given.Length; count++)
            {
                state = state.Added(given[count], length);
                if (double.IsFinite(given[count]))
                {
                    low = Math.Min(low, given[count]);
                    high = Math.Max(high, given[count]);
                }

                var expected = DataStreamerState.Empty with
                {
                    DataMin = low,
                    DataMax = high,
                    NextIndex = (count + 1) % length,
                    NewestIndex = count % length,
                    CountTotal = count + 1,
                };
                if (state != expected)
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
