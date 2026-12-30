// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Holds plain versions of the technical studies, and the series that they are checked on.</summary>
internal static class IndicatorModels
{
    /// <summary>The largest difference allowed between a study and its plain version.</summary>
    private const double Tolerance = 0.001;

    /// <summary>How many values are drawn for each gap.</summary>
    private const int ValuesPerGap = 8;

    /// <summary>The top of the Relative Strength Index.</summary>
    private const double FullStrength = 100;

    /// <summary>The divisor of a pair of values.</summary>
    private const double Half = 2;

    /// <summary>Gets a generator of values where one in nine is a gap.</summary>
    internal static Gen<double> Sample { get; } = Weighted.Choose(
        Weighted.Of(ValuesPerGap, PlotGenerators.Value),
        Weighted.Of(1, Gen.OneOf(double.NaN, double.PositiveInfinity, double.NegativeInfinity)));

    /// <summary>Gets a generator of series long enough for every study, some with no gaps.</summary>
    internal static Gen<PlotSeriesData> Series { get; } = Gen.Select(
        PlotGenerators.Name,
        Gen.Int[0, 3],
        Gen.OneOf(Sample.Array[0, 100], PlotGenerators.Value.Array[0, 100]),
        Gen.Enum<PlotXAxisKind>(),
        static (name, axis, y, kind) => new PlotSeriesData(new(name, axis), Positions(y.Length), y, kind));

    /// <summary>Numbers the points of a series.</summary>
    /// <param name="count">The number of points.</param>
    /// <returns>The positions, from zero.</returns>
    internal static double[] Positions(int count)
    {
        var x = new double[count];
        for (var i = 0; i < count; i++)
        {
            x[i] = i;
        }

        return x;
    }

    /// <summary>Checks two series of values match, with gaps in the same places.</summary>
    /// <param name="actual">The values calculated.</param>
    /// <param name="expected">The values of the plain version.</param>
    /// <returns>Whether they match.</returns>
    internal static bool Close(IReadOnlyList<double> actual, IReadOnlyList<double> expected)
    {
        if (actual.Count != expected.Count)
        {
            return false;
        }

        for (var i = 0; i < actual.Count; i++)
        {
            if (!IsSame(actual[i], expected[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks two values match, including gaps and the infinities a lagging line carries over.</summary>
    /// <param name="actual">The value calculated.</param>
    /// <param name="expected">The value of the plain version.</param>
    /// <returns>Whether they match.</returns>
    internal static bool IsSame(double actual, double expected)
    {
        if (double.IsNaN(expected))
        {
            return double.IsNaN(actual);
        }

        return double.IsInfinity(expected)
            ? double.IsInfinity(actual) && Math.Sign(actual) == Math.Sign(expected)
            : Math.Abs(actual - expected) <= Tolerance;
    }

    /// <summary>Checks a study result has the values, name and axis expected of it.</summary>
    /// <param name="result">The result.</param>
    /// <param name="source">The series studied.</param>
    /// <param name="suffix">The text added to the name.</param>
    /// <param name="expected">The values of the plain version.</param>
    /// <returns>Whether the result is right.</returns>
    internal static bool IsStudy(PlotSeriesData result, PlotSeriesData source, string suffix, IReadOnlyList<double> expected) =>
        result.Key == new PlotSeriesKey($"{source.Key.Name} {suffix}", source.Key.Axis)
        && result.XAxisKind == source.XAxisKind
        && PlotGenerators.Matches(result.X, source.X)
        && Close(result.Y, expected);

    /// <summary>Gets the full window that ends at a point.</summary>
    /// <param name="y">The values.</param>
    /// <param name="last">The last index of the window.</param>
    /// <param name="period">The window length.</param>
    /// <returns>The window, or null when it is short or has a gap.</returns>
    internal static double[]? Window(IReadOnlyList<double> y, int last, int period)
    {
        if (last - period + 1 < 0)
        {
            return null;
        }

        var window = new double[period];
        for (var i = 0; i < period; i++)
        {
            window[i] = y[last - period + 1 + i];
            if (!double.IsFinite(window[i]))
            {
                return null;
            }
        }

        return window;
    }

    /// <summary>Averages each full window.</summary>
    /// <param name="y">The values.</param>
    /// <param name="period">The window length.</param>
    /// <returns>The means.</returns>
    internal static double[] Means(IReadOnlyList<double> y, int period)
    {
        var result = new double[y.Count];
        for (var i = 0; i < y.Count; i++)
        {
            result[i] = Window(y, i, period) is { } window ? Mean(window) : double.NaN;
        }

        return result;
    }

    /// <summary>Gets the population standard deviation of each full window.</summary>
    /// <param name="y">The values.</param>
    /// <param name="period">The window length.</param>
    /// <returns>The deviations.</returns>
    internal static double[] Deviations(IReadOnlyList<double> y, int period)
    {
        var result = new double[y.Count];
        for (var i = 0; i < y.Count; i++)
        {
            result[i] = double.NaN;
            if (Window(y, i, period) is not { } window)
            {
                continue;
            }

            var mean = Mean(window);
            var squares = 0D;
            foreach (var value in window)
            {
                squares += (value - mean) * (value - mean);
            }

            result[i] = Math.Sqrt(squares / period);
        }

        return result;
    }

    /// <summary>Smooths values with an exponential average that starts again after a gap.</summary>
    /// <param name="y">The values.</param>
    /// <param name="period">The smoothing period.</param>
    /// <returns>The averages.</returns>
    internal static double[] Exponential(IReadOnlyList<double> y, int period)
    {
        var result = new double[y.Count];
        var weight = Half / (period + 1);
        for (var i = 0; i < y.Count; i++)
        {
            var isFirst = i == 0 || double.IsNaN(result[i - 1]);
            var next = isFirst ? y[i] : (y[i] * weight) + (result[i - 1] * (1 - weight));
            result[i] = double.IsFinite(y[i]) ? next : double.NaN;
        }

        return result;
    }

    /// <summary>Calculates Wilder's Relative Strength Index, one run of values at a time.</summary>
    /// <param name="y">The values.</param>
    /// <param name="period">The period.</param>
    /// <returns>The index.</returns>
    internal static double[] Strength(IReadOnlyList<double> y, int period)
    {
        var result = new double[y.Count];
        var changes = new List<double>();
        for (var i = 0; i < y.Count; i++)
        {
            result[i] = double.NaN;
            if (i == 0 || !double.IsFinite(y[i]) || !double.IsFinite(y[i - 1]))
            {
                changes.Clear();
                continue;
            }

            changes.Add(y[i] - y[i - 1]);
            if (changes.Count < period)
            {
                continue;
            }

            var gain = Wilder(changes, period, 1);
            var loss = Wilder(changes, period, -1);
            result[i] = loss == 0 ? FullStrength : FullStrength - (FullStrength / (1 + (gain / loss)));
        }

        return result;
    }

    /// <summary>Subtracts one series of values from another.</summary>
    /// <param name="first">The values to subtract from.</param>
    /// <param name="second">The values to subtract.</param>
    /// <returns>The differences.</returns>
    internal static double[] Difference(IReadOnlyList<double> first, IReadOnlyList<double> second)
    {
        var result = new double[first.Count];
        for (var i = 0; i < result.Length; i++)
        {
            result[i] = first[i] - second[i];
        }

        return result;
    }

    /// <summary>Gets the middle of the range of each full window.</summary>
    /// <param name="y">The values.</param>
    /// <param name="period">The window length.</param>
    /// <returns>The midpoints.</returns>
    internal static double[] Midpoints(IReadOnlyList<double> y, int period)
    {
        var result = new double[y.Count];
        for (var i = 0; i < y.Count; i++)
        {
            result[i] = Window(y, i, period) is { } window
                ? (PlotGenerators.Smallest(window) + PlotGenerators.Largest(window)) / Half
                : double.NaN;
        }

        return result;
    }

    /// <summary>Moves values along a series, leaving gaps where nothing moves to.</summary>
    /// <param name="values">The values.</param>
    /// <param name="offset">How far to move them; negative moves them back.</param>
    /// <returns>The moved values.</returns>
    internal static double[] Shift(IReadOnlyList<double> values, int offset)
    {
        var result = new double[values.Count];
        for (var i = 0; i < values.Count; i++)
        {
            var from = i - offset;
            result[i] = from >= 0 && from < values.Count ? values[from] : double.NaN;
        }

        return result;
    }

    /// <summary>Averages the moves in one direction, seeding with the mean of the first period.</summary>
    /// <param name="changes">The changes, at least as many as the period.</param>
    /// <param name="period">The period.</param>
    /// <param name="direction">One for rises, minus one for falls.</param>
    /// <returns>The average move.</returns>
    private static double Wilder(List<double> changes, int period, int direction)
    {
        var average = 0D;
        for (var i = 0; i < changes.Count; i++)
        {
            var move = Math.Max(0, changes[i] * direction);
            average = i < period ? average + (move / period) : ((average * (period - 1)) + move) / period;
        }

        return average;
    }

    /// <summary>Averages some values.</summary>
    /// <param name="values">The values, at least one.</param>
    /// <returns>The mean.</returns>
    private static double Mean(double[] values)
    {
        var sum = 0D;
        foreach (var value in values)
        {
            sum += value;
        }

        return sum / values.Length;
    }
}
