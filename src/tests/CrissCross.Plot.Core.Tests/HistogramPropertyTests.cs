// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemoryLimitCases;
using static CrissCross.Plot.Core.Tests.ReportedFaultCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="Histogram"/> keeps every value it is given.</summary>
public sealed partial class HistogramPropertyTests
{
    /// <summary>The most bins or values to try.</summary>
    private const int MaximumCount = 30;

    /// <summary>The largest value to count.</summary>
    private const double MaximumValue = 100;

    /// <summary>The largest rounding error allowed in a sum of shares.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Lists that hold at least two different values.</summary>
    private static readonly Gen<double[]> _values = Gen.Double[-MaximumValue, MaximumValue].Array[2, MaximumCount]
        .Where(static values => Array.Exists(values, value => !Exactly.Same(value, values[0])));

    /// <summary>Checks a histogram with a set number of bins counts every value it was built from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithBinCount_CountsEveryValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_values, Gen.Int[1, MaximumCount], Drawn.Of), static input =>
        {
            var histogram = Histogram.WithBinCount(input.Second, input.First);
            return histogram.Counts.Length == input.Second && histogram.GetCumulativeCounts()[^1] == input.First.Length;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a histogram with a set bin size counts every value it was built from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithBinSize_CountsEveryValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_values, Gen.Double[1, MaximumValue], Drawn.Of), static input =>
            Histogram.WithBinSize(input.Second, input.First).GetCumulativeCounts()[^1] == input.First.Length);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a value just below the last edge is counted, not lost to rounding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_AcceptsTheValueJustBelowTheLastEdge()
    {
        var inputs = Gen.Select(Gen.Int[1, MaximumCount], Gen.Double[-MaximumValue, 0], Gen.Double[1, MaximumValue], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var histogram = Histogram.WithBinCount(input.First, input.Second, input.Third);
            histogram.Add(Math.BitDecrement(input.Third));
            return histogram.Counts[^1] == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks whole numbers land in the bin that starts at or below them, and outliers go only where asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_MatchesCountingByHand()
    {
        var inputs = Gen.Select(Gen.Int[1, MaximumCount], Gen.Int[-MaximumCount, MaximumCount + MaximumCount].Array[0, MaximumCount], Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (bins, values, includeOutliers) = input;
            var expected = new int[bins];
            foreach (var value in values)
            {
                if (includeOutliers || (value >= 0 && value <= bins))
                {
                    expected[Math.Clamp(value, 0, bins - 1)]++;
                }
            }

            var histogram = Histogram.WithBinSize(1, 0, bins);
            histogram.IncludeOutliers = includeOutliers;
            histogram.AddRange(Array.ConvertAll(values, static value => (double)value));
            return histogram.Counts.SequenceEqual(expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks shares add up to the scale, the tallest bin reaches the maximum, and clearing empties every bin.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shares_AddUpToTheScale()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_values, Gen.Double[1, MaximumValue], Drawn.Of), static input =>
        {
            var histogram = Histogram.WithBinCount(MaximumCount, input.First);
            double total = 0;
            foreach (var share in histogram.GetProbability(input.Second))
            {
                total += share;
            }

            double tallest = 0;
            foreach (var height in histogram.GetNormalized(input.Second))
            {
                tallest = Math.Max(tallest, height);
            }

            var last = histogram.GetCumulativeProbability(input.Second)[^1];
            histogram.Clear();
            return Math.Abs(total - input.Second) < Tolerance
                && Math.Abs(tallest - input.Second) < Tolerance
                && Math.Abs(last - input.Second) < Tolerance
                && histogram.GetCumulativeCounts()[^1] == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a missing number is not counted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_IgnoresNaN()
    {
        var histogram = Histogram.WithBinCount(MaximumCount, 0, 1);
        histogram.IncludeOutliers = true;

        histogram.Add(double.NaN);

        await Assert.That(histogram.GetCumulativeCounts()[^1]).IsEqualTo(0);
    }

    /// <summary>The copy keeps every value and reports the lowest and highest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureValues_CopiesAndMeasures() =>
        await Assert.That(PropertyCheck.Holds(Gen.Double[-1e9, 1e9].Array[1, 20], static values =>
        {
            var measured = Histogram.MeasureValues(values);
            var sorted = values.AsSpan().ToArray();
            Array.Sort(sorted);
            return measured.Values.AsSpan().SequenceEqual(values) && !ReferenceEquals(measured.Values, values)
                && measured.Min.CompareTo(sorted[0]) == 0 && measured.Max.CompareTo(sorted[^1]) == 0;
        })).IsGreaterThan(0);

    /// <summary>Checks no request makes a histogram without a bin: it is refused, with the argument named.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Histograms_AlwaysHaveABinOrAreRefused()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-AbsentInputCases.Most, 0], Gen.Int[1, AbsentInputCases.Most], Drawn.Of), static input =>
        {
            var (count, size) = input;
            double[] values = [0, size];
            var noBins = AbsentInputCases.Refused(() => _ = Histogram.WithBinCount(count, 0, size));
            var endless = AbsentInputCases.Refused(() => _ = Histogram.WithBinSize(double.PositiveInfinity, values));
            var unknown = AbsentInputCases.Refused(() => _ = Histogram.WithBinSize(1, [double.NaN, size]));
            var huge = Histogram.WithBinSize(size * size * AbsentInputCases.Most * AbsentInputCases.Most * AbsentInputCases.Most, 0, size);
            return noBins && endless && unknown && huge.Counts.Length == 1 && huge.GetNormalized(1).Length == 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a histogram holds no more than the limit of bins, or says that the bins are too many.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Histograms_StayWithinTheBinLimit()
    {
        var checks = PropertyCheck.Holds(Gen.Select(MemoryLimitCases.Size, Gen.Int[0, 12], Drawn.Of), static input =>
        {
            var (binSize, power) = input;
            var highest = Math.Pow(MemoryLimitCases.Ten, power);
            double[] values = [0, highest];
            return WithinLimit(() => Histogram.WithBinSize(binSize, values).Counts.Length, MemoryLimitCases.SampleDefaults.MaximumHistogramBins)
                && WithinLimit(() => Histogram.WithBinSize(binSize, 0, highest).Counts.Length, MemoryLimitCases.SampleDefaults.MaximumHistogramBins);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks shares and heights of a histogram with nothing counted are zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Histogram_WithNothingCountedIsAllZero()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, ReportedFaultCases.Maximum], static count =>
        {
            var histogram = Histogram.WithBinCount(count, 0, count);
            return Zeroes(histogram.GetProbability(), count)
                && Zeroes(histogram.GetNormalized(), count)
                && Zeroes(histogram.GetCumulativeProbability(), count);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks bins of a size cover the whole range asked for, without a spare one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Histogram_BinsCoverTheRange()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[1, ReportedFaultCases.Maximum],
            Gen.Int[1, ReportedFaultCases.Size],
            Gen.Int[-ReportedFaultCases.Size, ReportedFaultCases.Size],
            Drawn.Of),
            static input =>
        {
            var (tenthsPerBin, tenthsWide, tenthsStart) = input;
            var size = tenthsPerBin / ReportedFaultCases.Tenths;
            var first = tenthsStart / ReportedFaultCases.Tenths;
            var last = (tenthsStart + tenthsWide) / ReportedFaultCases.Tenths;
            var histogram = Histogram.WithBinSize(size, first, last);
            histogram.Add(last);
            var bins = (tenthsWide + tenthsPerBin - 1) / tenthsPerBin;
            return histogram.Counts.Length == bins && histogram.Edges[^1] >= last && histogram.Counts[^1] == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a histogram whose last edge rounds short gains a bin, within its limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Histograms_CoverTheHighestValueDespiteRounding()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedBranchContractCases.Most], static size =>
        {
            const double Lowest = -1.5;
            const double Highest = 18_014_398_509_481_984;
            const double BinSize = 4_503_599_627_370_496;
            double[] values = [Lowest, Highest];
            var histogram = Statistics.Histogram.WithBinSize(BinSize, values);
            return histogram.Counts.Length > Highest / BinSize && size > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks histogram shares add to one, and impossible bins are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Histogram_SharesAddToTheScale()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, SmallCases.Maximum].Array[2, SmallCases.Maximum], static input =>
        {
            var values = Array.ConvertAll(input, static value => (double)value);
            values[0] = -1;
            var histogram = Statistics.Histogram.WithBinCount(values.Length, values);
            double total = 0;
            foreach (var share in histogram.GetProbability())
            {
                total += share;
            }

            var normalized = histogram.GetNormalized();
            var cumulative = histogram.GetCumulativeProbability();
            return Math.Abs(total - 1) < SmallCases.Tolerance && Math.Abs(cumulative[^1] - 1) < SmallCases.Tolerance
                && Math.Abs(Array.FindAll(normalized, static n => Math.Abs(n - 1) < SmallCases.Tolerance).Length) > 0
                && Math.Abs(histogram.FirstBinSize - (histogram.Edges[1] - histogram.Edges[0])) < SmallCases.Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => Statistics.Histogram.WithBinSize(1, 1, 1)).Throws<ArgumentException>();
        await Assert.That(static () => Statistics.Histogram.WithBinSize(1, [])).Throws<InvalidOperationException>();
        await Assert.That(static () => Statistics.Histogram.WithBinSize(1, [1D, 1D])).Throws<ArgumentException>();
        await Assert.That(static () => Statistics.Histogram.WithBinCount(1, 1D, 1D)).Throws<ArgumentException>();
        await Assert.That(static () => Statistics.Histogram.WithBinCount(1, [])).Throws<InvalidOperationException>();
    }

    /// <summary>Checks bins made from a range start at its start, step by the size, and reach its end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BinsOfASize_CoverARange()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[-StatisticsCases.Most, StatisticsCases.Most],
            Gen.Int[1, StatisticsCases.Most],
            Gen.Int[1, StatisticsCases.Most],
            Gen.Bool,
            Drawn.Of),
            static input =>
        {
            var (first, tenths, count, partial) = input;
            var size = tenths * StatisticsCases.Tenth;

            // The end is worked out apart from the size, so that rounding can leave the last step short of it.
            var last = ((first / StatisticsCases.Tenth) + (count * tenths) + (partial ? tenths * StatisticsCases.Box : 0)) / (1 / StatisticsCases.Tenth);
            var histogram = Histogram.WithBinSize(size, first, last);
            var bins = partial ? count + 1 : count;
            var ok = histogram.Counts.Length == bins && histogram.Edges.Length == bins + 1 && histogram.Bins.Length == bins
                && histogram.Edges[^1] >= last
                && Math.Abs(histogram.Edges[^1] - Math.Max(first + (bins * size), last)) < StatisticsCases.Close;
            for (var index = 0; ok && index < bins; index++)
            {
                ok = Math.Abs(histogram.Edges[index] - (first + (index * size))) < StatisticsCases.Close && Math.Abs(histogram.Bins[index] - histogram.Edges[index]) < StatisticsCases.Close;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks bins made from values reach the highest one, with no empty bin beyond it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BinsOfASize_CoverValuesWithoutASpareBin()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[-StatisticsCases.Most, StatisticsCases.Most],
            Gen.Int[1, StatisticsCases.Most],
            Gen.Int[1, StatisticsCases.Most],
            Gen.Bool,
            Drawn.Of),
            static input =>
        {
            var (first, tenths, count, partial) = input;
            var size = tenths * StatisticsCases.Tenth;
            var highest = first + (count * size) + (partial ? size / StatisticsCases.Pair : 0);
            var histogram = Histogram.WithBinSize(size, [highest, first]);
            var reaches = histogram.Edges[^1] >= highest && histogram.Edges[^StatisticsCases.Pair] < highest - StatisticsCases.Close;
            return reaches && histogram.Counts[0] + histogram.Counts[^1] == (histogram.Counts.Length == 1 ? StatisticsCases.Pair + StatisticsCases.Pair : StatisticsCases.Pair);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a set number of bins shares a range evenly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ASetNumberOfBins_SharesTheRange()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.Int[-StatisticsCases.Most, StatisticsCases.Most], Gen.Int[1, StatisticsCases.Most], Gen.Int[1, StatisticsCases.Most], Drawn.Of),
            static input =>
        {
            var (first, span, count) = input;
            var histogram = Histogram.WithBinCount(count, first, first + span);
            var ok = histogram.Counts.Length == count && Math.Abs(histogram.Edges[^1] - (first + span)) < StatisticsCases.Close;
            for (var index = 0; ok && index <= count; index++)
            {
                ok = Math.Abs(histogram.Edges[index] - (first + ((double)index * span / count))) < StatisticsCases.Close;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks more bins than the limits given allow are refused, however the histogram is asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LimitsGiven_BoundEveryWayOfMakingOne()
    {
        var checks = PropertyCheck.Holds(Gen.Int[StatisticsCases.Pair, StatisticsCases.Most], static limit =>
        {
            var limits = PlotResourceLimits.Default with { MaximumHistogramBins = limit };
            double[] fitting = [0, limit];
            double[] over = [0, limit + 1];
            double[] partly = [0, limit + StatisticsCases.Box];
            var allowed = Histogram.WithBinSize(1, fitting, limits).Counts.Length == limit
                && Histogram.WithBinSize(1, 0, limit, limits).Counts.Length == limit
                && Histogram.WithBinCount(limit, fitting, limits).Counts.Length == limit
                && Histogram.WithBinCount(limit, 0, 1, limits).Counts.Length == limit;
            return allowed
                && StatisticsCases.Refused<ArgumentOutOfRangeException>(() => _ = Histogram.WithBinSize(1, over, limits))
                && StatisticsCases.Refused<ArgumentOutOfRangeException>(() => _ = Histogram.WithBinSize(1, partly, limits))
                && StatisticsCases.Refused<ArgumentOutOfRangeException>(() => _ = Histogram.WithBinSize(1, 0, limit + 1, limits))
                && StatisticsCases.Refused<ArgumentOutOfRangeException>(() => _ = Histogram.WithBinCount(limit + 1, over, limits))
                && StatisticsCases.Refused<ArgumentOutOfRangeException>(() => _ = Histogram.WithBinCount(limit + 1, 0, 1, limits));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a histogram refuses nothing to count, and a bin size that is not positive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadRequests_AreRefused()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-StatisticsCases.Most, 0], static size =>
        {
            double[] two = [0, 1];
            var sizes = StatisticsCases.Refused<ArgumentOutOfRangeException>(() => _ = Histogram.WithBinSize(size, two))
                && StatisticsCases.Refused<ArgumentOutOfRangeException>(() => _ = Histogram.WithBinSize(size, 0, 1));
            var absent = StatisticsCases.Refused<ArgumentNullException>(static () => _ = Histogram.WithBinSize(1, null!))
                && StatisticsCases.Refused<ArgumentNullException>(static () => _ = Histogram.WithBinCount(1, null!));
            double[] none = [];
            var message = string.Empty;
            try
            {
                _ = Histogram.WithBinCount(1, none);
            }
            catch (InvalidOperationException error)
            {
                message = error.Message;
            }

            return sizes && absent && message.Contains("no elements", StringComparison.Ordinal);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the shares of a histogram with nothing counted are all zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NothingCounted_GivesZeroShares()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, StatisticsCases.Most], static count =>
        {
            var histogram = Histogram.WithBinCount(count, 0, 1);
            var zeros = new double[count];
            return histogram.GetProbability().AsSpan().SequenceEqual(zeros) && histogram.GetNormalized().AsSpan().SequenceEqual(zeros)
                && histogram.GetCumulativeProbability().AsSpan().SequenceEqual(zeros);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks histogram bars stand on their bins, as wide as the chosen fraction of a bin.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HistogramBars_StandOnTheirBins()
    {
        var inputs = Gen.Select(Gen.Double[0, PlottablePlacementCases.Span].Array[PlottablePlacementCases.Samples], Gen.Int[1, 4], Gen.Int[1, 10], Drawn.Of);
        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            var (values, bins, tenths) = input;
            using var plot = Picture.Blank();
            var histogram = Statistics.Histogram.WithBinCount(bins, values);
            var bars = plot.Add.Histogram(histogram);
            bars.BarWidthFraction = tenths / PlottablePlacementCases.Tenth;
            _ = Picture.Of(plot);

            var counts = histogram.Counts;
            var most = 0;
            var placed = bars.Bars.Count == histogram.Bins.Length && !bars.LabelStyle.IsVisible;
            for (var index = 0; index < bars.Bars.Count; index++)
            {
                var left = histogram.Edges[index];
                var right = histogram.Edges[index + 1];
                most = Math.Max(most, counts[index]);
                placed &= Exactly.Same(bars.Bars[index].Position, (left + right) / PlottablePlacementCases.Rounding)
                    && Exactly.Same(bars.Bars[index].Size, (right - left) * (tenths / PlottablePlacementCases.Tenth))
                    && Exactly.Same(bars.Bars[index].Value, counts[index]);
            }

            var limits = bars.GetAxisLimits();
            return placed && Exactly.Same(limits.Left, histogram.Edges[0]) && Exactly.Same(limits.Right, histogram.Edges[^1])
                && Exactly.Same(limits.Bottom, 0) && Exactly.Same(limits.Top, most) && PlottablePlacementCases.Count(bars) == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
