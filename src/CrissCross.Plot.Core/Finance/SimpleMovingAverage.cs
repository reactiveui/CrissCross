// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.Statistics;

namespace CrissCross.Plot.Finance;

/// <summary>Calculates a simple moving average and corresponding date arrays.</summary>
[System.Diagnostics.DebuggerDisplay("SimpleMovingAverage: {Means}")]
public class SimpleMovingAverage
{
    /// <summary>Initializes a new instance of the <see cref="SimpleMovingAverage"/> class.</summary>
    /// <param name="ohlcs">The OHLC data.</param>
    /// <param name="n">The moving-average window size.</param>
    public SimpleMovingAverage(IReadOnlyList<OHLC> ohlcs, int n)
    {
        var prices = new double[ohlcs.Count];
        for (int i = 0; i < ohlcs.Count; i++)
        {
            prices[i] = ohlcs[i].Close;
        }

        var means = Series.MovingAverage(prices, n);
        var skippedCount = n - 1;
        var dateTimes = new DateTimeOffset[means.Length];
        var dates = new double[means.Length];
        for (int i = 0; i < dateTimes.Length; i++)
        {
            dateTimes[i] = ohlcs[i + skippedCount].DateTime;
            dates[i] = dateTimes[i].DateTime.ToOADate();
        }

        Means = Array.AsReadOnly(means);
        DateTimes = Array.AsReadOnly(dateTimes);
        Dates = Array.AsReadOnly(dates);
    }

    /// <summary>Gets the moving-average values.</summary>
    public IReadOnlyList<double> Means { get; }

    /// <summary>Gets the timestamps corresponding to the moving-average values.</summary>
    public IReadOnlyList<DateTimeOffset> DateTimes { get; }

    /// <summary>Gets the OLE Automation dates corresponding to the moving-average values.</summary>
    public IReadOnlyList<double> Dates { get; }
}
