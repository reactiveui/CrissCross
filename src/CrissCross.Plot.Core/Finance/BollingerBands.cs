// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.Statistics;

namespace CrissCross.Plot.Finance;

/// <summary>Calculates Bollinger Bands and their corresponding dates for OHLC data.</summary>
[System.Diagnostics.DebuggerDisplay("BollingerBands: {Means}")]
public class BollingerBands
{
    /// <summary>The sd coeff used when none is given.</summary>
    private const double DefaultSdCoeff = 2;

    /// <summary>Initializes a new instance of the <see cref="BollingerBands"/> class.</summary>
    /// <param name="ohlcs">The OHLC data.</param>
    /// <param name="n">The moving-average window size.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public BollingerBands(List<OHLC> ohlcs, int n)
        : this(ohlcs, n, DefaultSdCoeff)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="BollingerBands"/> class.</summary>
    /// <param name="ohlcs">The OHLC data.</param>
    /// <param name="n">The moving-average window size.</param>
    /// <param name="standardDeviationCoefficient">The standard-deviation multiplier.</param>
    public BollingerBands(List<OHLC> ohlcs, int n, double standardDeviationCoefficient)
    {
        var prices = new double[ohlcs.Count];
        for (int i = 0; i < ohlcs.Count; i++)
        {
            prices[i] = ohlcs[i].Close;
        }

        var simpleMovingAverage = Series.MovingAverage(prices, n, preserveLength: true);
        var movingStandardDeviation = Series.SimpleMovingStandardDeviation(prices, n, preserveLength: true);
        var skippedCount = n - 1;
        var resultCount = prices.Length - skippedCount;
        var means = new double[resultCount];
        var upper = new double[resultCount];
        var lower = new double[resultCount];
        var dateTimes = new DateTimeOffset[resultCount];
        var dates = new double[resultCount];

        for (int i = 0; i < resultCount; i++)
        {
            var sourceIndex = i + skippedCount;
            means[i] = simpleMovingAverage[sourceIndex];
            lower[i] = simpleMovingAverage[sourceIndex] - (standardDeviationCoefficient * movingStandardDeviation[sourceIndex]);
            upper[i] = simpleMovingAverage[sourceIndex] + (standardDeviationCoefficient * movingStandardDeviation[sourceIndex]);
            dateTimes[i] = ohlcs[sourceIndex].DateTime;
            dates[i] = dateTimes[i].DateTime.ToOADate();
        }

        Means = Array.AsReadOnly(means);
        UpperValues = Array.AsReadOnly(upper);
        LowerValues = Array.AsReadOnly(lower);
        DateTimes = Array.AsReadOnly(dateTimes);
        Dates = Array.AsReadOnly(dates);
    }

    /// <summary>Gets the simple moving average values.</summary>
    public IReadOnlyList<double> Means { get; }

    /// <summary>Gets the upper band values.</summary>
    public IReadOnlyList<double> UpperValues { get; }

    /// <summary>Gets the lower band values.</summary>
    public IReadOnlyList<double> LowerValues { get; }

    /// <summary>Gets the timestamps corresponding to the band values.</summary>
    public IReadOnlyList<DateTimeOffset> DateTimes { get; }

    /// <summary>Gets the OLE Automation dates corresponding to the band values.</summary>
    public IReadOnlyList<double> Dates { get; }
}
