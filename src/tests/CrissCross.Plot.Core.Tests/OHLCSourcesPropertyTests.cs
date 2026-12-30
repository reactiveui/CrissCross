// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the ranges of generated price bars.</summary>
public sealed partial class OHLCSourcesPropertyTests
{
    /// <summary>Verifies the limits cover every date and price with nothing to spare.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLimits_AnyBars_AreTheirExtremes()
    {
        var bar = Gen.Select(Gen.Int[0, 1000], Gen.Int[0, 100], Gen.Int[0, 100], Drawn.Of);

        var checks = PropertyCheck.Holds(bar.Array[1, 8], static bars =>
        {
            var start = DateTime.UnixEpoch;
            var values = new OHLC[bars.Length];
            var first = DateTime.MaxValue;
            var last = DateTime.MinValue;
            var low = double.PositiveInfinity;
            var high = double.NegativeInfinity;
            for (var index = 0; index < bars.Length; index++)
            {
                var (day, bottom, height) = bars[index];
                values[index] = new() { DateTime = start.AddDays(day), Low = bottom, High = bottom + height };
                first = values[index].DateTime.DateTime < first ? values[index].DateTime.DateTime : first;
                last = values[index].DateTime.DateTime > last ? values[index].DateTime.DateTime : last;
                low = Math.Min(low, bottom);
                high = Math.Max(high, bottom + height);
            }

            var limits = OHLCSources.GetLimits(values);
            var prices = OHLCSources.GetPriceRange(values, 0, values.Length - 1);

            return limits == new AxisLimits(NumericConversion.ToNumber(first), NumericConversion.ToNumber(last), low, high)
                && prices == new CoordinateRange(low, high);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
