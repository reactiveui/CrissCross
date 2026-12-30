// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="BollingerBandsResult"/>.</summary>
public sealed class BollingerBandsResultPropertyTests
{
    /// <summary>Checks a result keeps its three bands, and compares by each of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Result_KeepsAndComparesItsBands()
    {
        Gen.Select(IndicatorModels.Series, IndicatorModels.Series, IndicatorModels.Series, Drawn.Of).Sample(static (middle, upper, lower) =>
        {
            var result = new BollingerBandsResult(middle, upper, lower);
            var other = PlotSeriesData.Numeric("Other", 0, [], []);
            return ReferenceEquals(result.Middle, middle) && ReferenceEquals(result.Upper, upper) && ReferenceEquals(result.Lower, lower)
                && result == new BollingerBandsResult(middle, upper, lower)
                && result != result with { Middle = other }
                && result != result with { Upper = other }
                && result != result with { Lower = other };
        });

        await Assert.That(new BollingerBandsResult(null!, null!, null!).Middle).IsNull();
    }
}
