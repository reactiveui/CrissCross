// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Threading.Tasks;

using CrissCross.Compat;
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot;

/// <summary>Provides cached min/max ranges for repeated queries over a numeric list.</summary>
[System.Diagnostics.DebuggerDisplay("MinMaxCache: {CachePeriod}")]
public class MinMaxCache
{
    /// <summary>The default number of source values in each cached range.</summary>
    private const int DefaultCachePeriod = 1000;

    /// <summary>The source values queried by this cache.</summary>
    private readonly IReadOnlyList<double> _data;

    /// <summary>Cached ranges for complete cache periods.</summary>
    private readonly SignalRangeY[] _cache;

    /// <summary>Initializes a new instance of the <see cref="MinMaxCache"/> class using the default period.</summary>
    /// <param name="data">The values to query.</param>
    public MinMaxCache(IReadOnlyList<double> data)
        : this(data, DefaultCachePeriod)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MinMaxCache"/> class using the specified period.</summary>
    /// <param name="data">The values to query.</param>
    /// <param name="cachePeriod">The number of values in each cached range.</param>
    /// <exception cref="ArgumentNullException"><paramref name="data"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="cachePeriod"/> is not positive.</exception>
    public MinMaxCache(IReadOnlyList<double> data, int cachePeriod)
    {
        ArgumentExceptionHelper.ThrowIfNull(data);
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegativeOrZero(cachePeriod);

        _data = data;
        CachePeriod = cachePeriod;
        var cacheSize = data.Count / cachePeriod;
        _cache = new SignalRangeY[cacheSize];

        _ = Parallel.For(0, cacheSize, i => _cache[i] = Measure(data, i * cachePeriod, (i + 1) * cachePeriod));
    }

    /// <summary>Gets the number of source values in each cached period.</summary>
    public int CachePeriod { get; }

    /// <summary>Gets the minimum and maximum values in the specified half-open index range.</summary>
    /// <param name="start">The inclusive start index.</param>
    /// <param name="end">The exclusive end index.</param>
    /// <returns>The minimum and maximum values in the range.</returns>
    public SignalRangeY GetMinMax(int start, int end)
    {
        var firstCachedPeriod = (start / CachePeriod) + 1;
        var startOfCachedRange = firstCachedPeriod * CachePeriod;
        if (startOfCachedRange >= end)
        {
            return Measure(_data, start, end);
        }

        var lastCachedPeriod = end / CachePeriod;
        var before = Measure(_data, start, startOfCachedRange);
        var after = Measure(_data, lastCachedPeriod * CachePeriod, end);
        var min = Math.Min(before.Min, after.Min);
        var max = Math.Max(before.Max, after.Max);

        for (int i = firstCachedPeriod; i < lastCachedPeriod; i++)
        {
            var cachedRange = _cache[i];

            // A period with only missing values holds +infinity and -infinity, so each end joins only its own.
            min = cachedRange.Min < min ? cachedRange.Min : min;
            max = max < cachedRange.Max ? cachedRange.Max : max;
        }

        return new(min, max);
    }

    /// <summary>Gets the minimum and maximum of some values, apart from missing ones.</summary>
    /// <param name="data">The values.</param>
    /// <param name="start">The inclusive start index.</param>
    /// <param name="end">The exclusive end index.</param>
    /// <returns>The minimum and maximum, which are infinite when there is no value.</returns>
    internal static SignalRangeY Measure(IReadOnlyList<double> data, int start, int end)
    {
        if (start < end && ListSpans.TryGetSpan(data, out var values))
        {
            return NumberRanges.WithoutNaN(values[start..end]);
        }

        var min = double.PositiveInfinity;
        var max = double.NegativeInfinity;
        for (var i = start; i < end; i++)
        {
            var sample = data[i];
            min = sample < min ? sample : min;
            max = max < sample ? sample : max;
        }

        return new(min, max);
    }
}
