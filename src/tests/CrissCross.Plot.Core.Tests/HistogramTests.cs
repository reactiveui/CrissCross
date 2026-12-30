// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using static CrissCross.Plot.Core.Tests.MemoryLimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the values a histogram refuses to measure.</summary>
public sealed class HistogramTests
{
    /// <summary>No values and a missing sequence are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureValues_RefusesNothing()
    {
        using (Assert.Multiple())
        {
            await Assert.That(static () => Histogram.MeasureValues([])).Throws<InvalidOperationException>();
            await Assert.That(static () => Histogram.MeasureValues(null!)).Throws<ArgumentNullException>().WithParameterName("values");
        }
    }

    /// <summary>Checks one outlier is refused with a message that names the bin size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Histogram_RefusesAnOutlier()
    {
        var error = await Assert.That(static () => Histogram.WithBinSize(1, Outlying)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(error!.ParamName).IsEqualTo("binSize");
        await Assert.That(error.Message).Contains("larger bin size");
        await Assert.That(static () => Histogram.WithBinCount(int.MaxValue, 0, 1)).Throws<ArgumentOutOfRangeException>();
    }
}
