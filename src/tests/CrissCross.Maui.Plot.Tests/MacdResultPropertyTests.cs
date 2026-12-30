// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="MacdResult"/>.</summary>
public sealed class MacdResultPropertyTests
{
    /// <summary>Checks a result keeps its three series, and compares by each of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Result_KeepsAndComparesItsSeries()
    {
        Gen.Select(IndicatorModels.Series, IndicatorModels.Series, IndicatorModels.Series, Drawn.Of).Sample(static (macd, signal, histogram) =>
        {
            var result = new MacdResult(macd, signal, histogram);
            var other = PlotSeriesData.Numeric("Other", 0, [], []);
            return ReferenceEquals(result.Macd, macd) && ReferenceEquals(result.Signal, signal) && ReferenceEquals(result.Histogram, histogram)
                && result == new MacdResult(macd, signal, histogram)
                && result != result with { Macd = other }
                && result != result with { Signal = other }
                && result != result with { Histogram = other };
        });

        await Assert.That(new MacdResult(null!, null!, null!).Macd).IsNull();
    }
}
