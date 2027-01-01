// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="MinMaxCache"/> against a plain scan of the same values.</summary>
public sealed class MinMaxCachePropertyTests
{
    /// <summary>The most values to cache.</summary>
    private const int MaximumLength = 60;

    /// <summary>The longest cached period, so that some data has no complete period.</summary>
    private const int MaximumPeriod = 12;

    /// <summary>A period short enough for missing values to fill it.</summary>
    private const int ShortPeriod = 4;

    /// <summary>Checks every range matches a scan, whatever the cached period.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetMinMax_MatchesAScan()
    {
        var inputs = Gen.Select(Gen.Int[-MaximumPeriod, MaximumPeriod].Array[1, MaximumLength], Gen.Int[1, MaximumPeriod], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var values = Array.ConvertAll(input.First, static value => (double)value);
            return MatchesScan(new(values, input.Second), values);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks missing values are passed over, also where they fill a whole cached period.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetMinMax_PassesOverMissingValues()
    {
        var value = Gen.OneOf(Gen.Const(double.NaN), Gen.Int[-MaximumPeriod, MaximumPeriod].Select(static number => (double)number));
        var inputs = Gen.Select(value.Array[1, MaximumLength], Gen.Int[1, ShortPeriod], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (values, period) = input;
            MinMaxCache cache = new(values, period);
            for (var start = 0; start < values.Length; start++)
            {
                var lowest = double.PositiveInfinity;
                var highest = double.NegativeInfinity;
                for (var end = start + 1; end <= values.Length; end++)
                {
                    var next = values[end - 1];
                    lowest = next < lowest ? next : lowest;
                    highest = next > highest ? next : highest;
                    var actual = cache.GetMinMax(start, end);
                    if (!Exactly.Same(actual.Min, lowest) || !Exactly.Same(actual.Max, highest))
                    {
                        return false;
                    }
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks whole periods come from the cache, so that fewer than two periods of values are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetMinMax_ReadsLessThanTwoPeriods()
    {
        var inputs = Gen.Select(Gen.Int[1, MaximumLength], Gen.Int[1, MaximumPeriod], Gen.Int[0, MaximumLength], Gen.Int[0, MaximumLength], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (length, period, first, second) = input;
            CountedValues values = new(length);
            MinMaxCache cache = new(values, period);
            var start = Math.Min(first, second) % length;
            var end = Math.Max(first, second) % (length + 1);
            values.Reads = 0;
            _ = cache.GetMinMax(start, end);
            return values.Reads <= Math.Min(Math.Max(0, end - start), period + period - 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks values that are read one by one give the same range as those of an array.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_ReadsEveryKindOfListAlike()
    {
        var value = Gen.OneOf(Gen.Const(double.NaN), Gen.Int[-MaximumPeriod, MaximumPeriod].Select(static number => (double)number));

        var checks = PropertyCheck.Holds(value.Array[1, MaximumLength], static values =>
        {
            var expected = MinMaxCache.Measure(values, 0, values.Length);
            var actual = MinMaxCache.Measure(new ArraySegment<double>(values), 0, values.Length);
            return Exactly.Same(actual.Min, expected.Min) && Exactly.Same(actual.Max, expected.Max);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks no data and a period below one are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_RefusesNoDataAndAPeriodBelowOne()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-MaximumPeriod, 0], static period =>
            Refused(() => new MinMaxCache([1], period)) == nameof(ArgumentOutOfRangeException)
            && Refused(() => new MinMaxCache(null!, 1 - period)) == nameof(ArgumentNullException));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the cache answers every range up to but not including its end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinMaxCache_AnswersLikeTheArray()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            RangeStoreCases.SampleValues,
            Gen.Int[1, RangeStoreCases.Changes + RangeStoreCases.Changes],
            Gen.Int[0, RangeStoreCases.Most],
            Gen.Int[0, RangeStoreCases.Most],
            Drawn.Of),
            static input =>
        {
            var (values, period, first, second) = input;
            var cache = new MinMaxCache(values, period);
            var from = Math.Min(first, second) % values.Length;
            var to = (Math.Max(first, second) % values.Length) + 1;
            var range = cache.GetMinMax(Math.Min(from, to), to);
            var (low, high) = RangeStoreCases.Walk(values, Math.Min(from, to), to - 1);
            return cache.CachePeriod == period && range.Min.CompareTo(low) == 0 && range.Max.CompareTo(high) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares every range of a cache with a scan.</summary>
    /// <param name="cache">The cache.</param>
    /// <param name="values">The cached values.</param>
    /// <returns>Whether every range matches.</returns>
    private static bool MatchesScan(MinMaxCache cache, double[] values)
    {
        for (var start = 0; start < values.Length; start++)
        {
            var lowest = values[start];
            var highest = values[start];
            for (var end = start + 1; end <= values.Length; end++)
            {
                lowest = Math.Min(lowest, values[end - 1]);
                highest = Math.Max(highest, values[end - 1]);
                var actual = cache.GetMinMax(start, end);
                if (!Exactly.Same(actual.Min, lowest) || !Exactly.Same(actual.Max, highest))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Gets the name of the exception that making a cache throws.</summary>
    /// <param name="make">Makes the cache.</param>
    /// <returns>The name, or nothing.</returns>
    private static string Refused(Func<MinMaxCache> make)
    {
        try
        {
            _ = make();
            return string.Empty;
        }
        catch (ArgumentException refusal)
        {
            return refusal.GetType().Name;
        }
    }

    /// <summary>Counts how many values are read.</summary>
    /// <param name="length">The number of values.</param>
    private sealed class CountedValues(int length) : IReadOnlyList<double>
    {
        /// <summary>Gets or sets the number of reads so far, which only one thread makes after the cache is built.</summary>
        public int Reads { get; set; }

        /// <inheritdoc/>
        public int Count => length;

        /// <inheritdoc/>
        public double this[int index]
        {
            get
            {
                Reads++;
                return index;
            }
        }

        /// <inheritdoc/>
        public IEnumerator<double> GetEnumerator()
        {
            for (var index = 0; index < length; index++)
            {
                yield return index;
            }
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
