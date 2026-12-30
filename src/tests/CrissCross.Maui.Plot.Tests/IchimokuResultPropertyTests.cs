// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="IchimokuResult"/>.</summary>
public sealed class IchimokuResultPropertyTests
{
    /// <summary>Checks a result keeps its five lines, and compares by each of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Result_KeepsAndComparesItsLines()
    {
        IndicatorModels.Series.Array[5].Sample(static lines =>
        {
            var result = new IchimokuResult(lines[0], lines[1], lines[2], lines[3], lines[4]);
            var other = PlotSeriesData.Numeric("Other", 0, [], []);
            return ReferenceEquals(result.Conversion, lines[0]) && ReferenceEquals(result.Base, lines[1])
                && ReferenceEquals(result.LeadingSpanA, lines[2]) && ReferenceEquals(result.LeadingSpanB, lines[3])
                && ReferenceEquals(result.Lagging, lines[4])
                && result == new IchimokuResult(lines[0], lines[1], lines[2], lines[3], lines[4])
                && result != result with { Conversion = other }
                && result != result with { Base = other }
                && result != result with { LeadingSpanA = other }
                && result != result with { LeadingSpanB = other }
                && result != result with { Lagging = other };
        });

        await Assert.That(new IchimokuResult(null!, null!, null!, null!, null!).Base).IsNull();
    }
}
