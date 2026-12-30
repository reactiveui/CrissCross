// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AutoScalers;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks autoscaling against its formula written out, with values at the ends of the number line and past them.</summary>
internal static class AutoScalerCases
{
    /// <summary>The end of the default view.</summary>
    internal const double Default = 10;

    /// <summary>The furthest a view reaches.</summary>
    internal const double Far = double.MaxValue / 4;

    /// <summary>The share by which two numbers may differ and still be the same.</summary>
    internal const double Close = 1e-9;

    /// <summary>The share of a margin each side takes.</summary>
    internal const double Half = 0.5;

    /// <summary>The usual horizontal margin.</summary>
    internal const double UsualAcross = 0.1;

    /// <summary>The usual vertical margin.</summary>
    internal const double UsualUp = 0.15;

    /// <summary>The most points.</summary>
    internal const int Most = 4;

    /// <summary>A distance that puts data outside the view a plot starts with.</summary>
    internal const int Past = 100;

    /// <summary>Generates a bit for each point to hide.</summary>
    internal static readonly Gen<int> Hidden = Gen.Int[0, (1 << Most) - 1];

    /// <summary>Backs <see cref="SampleValues"/>.</summary>
    private static readonly double[] _sampleValues = [
        0, 1, -1, 2, 1e20, -1e20, 1e300, -1e300, double.MaxValue, -double.MaxValue, Far, -Far,
        double.PositiveInfinity, double.NegativeInfinity, double.NaN,
    ];

    /// <summary>Backs <see cref="Fractions"/>.</summary>
    private static readonly double[] _fractions = [0, 0.25, 8, -0.5];

    /// <summary>Backs <see cref="Scalings"/>.</summary>
    private static readonly Drawn<Action<AxisManager>, bool, bool>[] _scalings = [
        new(static axes => axes.AutoScale(), true, true),
        new(static axes => axes.AutoScaleX(), true, false),
        new(static axes => axes.AutoScaleY(), false, true),
        new(static axes => axes.AutoScaleExpand(), true, true),
        new(static axes => axes.AutoScaleExpandX(), true, false),
        new(static axes => axes.AutoScaleExpandY(), false, true),
        new(static axes => axes.AutoScale(axes.Bottom, axes.Left), true, true),
    ];

    /// <summary>Gets generates points.</summary>
    internal static Gen<Drawn<double, double>[]> Points => Gen.Select(Value, Value, Drawn.Of).Array[0, Most];

    /// <summary>Gets the values: ordinary, huge and not finite.</summary>
    internal static double[] SampleValues => [.. _sampleValues];

    /// <summary>Gets the margins: none, ordinary and large enough to overflow.</summary>
    internal static double[] Fractions => [.. _fractions];

    /// <summary>Gets every way of scaling, and which directions it scales.</summary>
    internal static Drawn<Action<AxisManager>, bool, bool>[] Scalings => [.. _scalings];

    /// <summary>Gets generates a value.</summary>
    internal static Gen<double> Value => Gen.Int[0, SampleValues.Length - 1].Select(static index => SampleValues[index]);

    /// <summary>Gets generates a margin.</summary>
    internal static Gen<double> Fraction => Gen.Int[0, Fractions.Length - 1].Select(static index => Fractions[index]);

    /// <summary>Gets whether a point is shown.</summary>
    /// <param name="hidden">A bit for each hidden point.</param>
    /// <param name="index">The point.</param>
    /// <returns><see langword="true"/> when shown.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool IsShown(int hidden, int index) => (hidden & (1 << index)) == 0;

    /// <summary>Gets the points that are shown.</summary>
    /// <param name="points">The points.</param>
    /// <param name="hidden">A bit for each hidden point.</param>
    /// <returns>The points shown.</returns>
    internal static Drawn<double, double>[] Shown(Drawn<double, double>[] points, int hidden)
    {
        List<Drawn<double, double>> shown = [];
        for (var index = 0; index < points.Length; index++)
        {
            if (IsShown(hidden, index))
            {
                shown.Add(points[index]);
            }
        }

        return [.. shown];
    }

    /// <summary>Checks each side of a direction has half its margin.</summary>
    /// <param name="scaler">The autoscaler.</param>
    /// <param name="across">The horizontal margin.</param>
    /// <param name="up">The vertical margin.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Shares(FractionalAutoScaler scaler, double across, double up) =>
        Same(scaler.LeftFraction, across * Half) && Same(scaler.RightFraction, across * Half)
        && Same(scaler.BottomFraction, up * Half) && Same(scaler.TopFraction, up * Half);

    /// <summary>Gets the least and greatest of the finite values, or the ends of nothing.</summary>
    /// <param name="points">The points.</param>
    /// <param name="across">Whether the horizontal values are taken.</param>
    /// <returns>The least and greatest.</returns>
    internal static Drawn<double, double> Extent(Drawn<double, double>[] points, bool across)
    {
        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        foreach (var (x, y) in points)
        {
            var value = across ? x : y;
            if (!Finite(value))
            {
                continue;
            }

            low = Math.Min(low, value);
            high = Math.Max(high, value);
        }

        return new(low, high);
    }

    /// <summary>Keeps a finite value within reach.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value, limited.</returns>
    internal static double Reach(double value) => Finite(value) ? Math.Max(-Far, Math.Min(Far, value)) : value;

    /// <summary>Gets whether a number is finite.</summary>
    /// <param name="value">The number.</param>
    /// <returns><see langword="true"/> when finite.</returns>
    internal static bool Finite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

    /// <summary>Moves the ends of a view with no length apart, by one or by the least a number that large can move.</summary>
    /// <param name="low">The lower end.</param>
    /// <param name="high">The upper end.</param>
    /// <returns>The ends.</returns>
    internal static Drawn<double, double> Padded(double low, double high) =>
        low.CompareTo(high) != 0
            ? new(low, high)
            : new(Math.Min(low - 1, Math.BitDecrement(low)), Math.Max(high + 1, Math.BitIncrement(high)));

    /// <summary>Works out one direction of the view asked for.</summary>
    /// <param name="points">The points.</param>
    /// <param name="across">Whether the horizontal direction is wanted.</param>
    /// <param name="before">The margin below.</param>
    /// <param name="after">The margin above.</param>
    /// <returns>The ends, or null where the margins overflow.</returns>
    internal static Drawn<double, double>? Asked(Drawn<double, double>[] points, bool across, double before, double after)
    {
        var (low, high) = Extent(points, across);
        if (!Finite(low) || !Finite(high))
        {
            low = -Default;
            high = Default;
        }

        var grown = Padded(Reach(low), Reach(high));
        low = grown.First;
        high = grown.Second;
        var span = high - low;
        var result = Drawn.Of(low - (span * before), high + (span * after));
        return Finite(result.First) && Finite(result.Second) && result.First.CompareTo(result.Second) != 0 ? result : null;
    }

    /// <summary>Works out one axis after scaling every axis.</summary>
    /// <param name="points">The points.</param>
    /// <param name="across">Whether the horizontal axis is wanted.</param>
    /// <param name="before">The margin below.</param>
    /// <param name="after">The margin above.</param>
    /// <param name="turned">Whether the axis runs backwards.</param>
    /// <returns>The ends of the axis.</returns>
    internal static Drawn<double, double> Scaled(Drawn<double, double>[] points, bool across, double before, double after, bool turned)
    {
        var raw = Extent(points, across);
        var low = Reach(raw.First);
        var high = Reach(raw.Second);
        var span = high - low;
        var first = low - (span * before);
        var second = high + (span * after);
        if (!Finite(first) || !Finite(second))
        {
            return raw;
        }

        var grown = Padded(first, second);
        first = grown.First;
        second = grown.Second;
        var padded = Drawn.Of(first, second);
        return turned ? new(padded.Second, padded.First) : padded;
    }

    /// <summary>Gets whether two numbers are the same but for rounding.</summary>
    /// <param name="first">One number.</param>
    /// <param name="second">The other.</param>
    /// <returns><see langword="true"/> when close.</returns>
    internal static bool Same(double first, double second) =>
        first.CompareTo(second) == 0 || (Finite(first) && Finite(second) && Math.Abs(first - second) <= Close * Math.Abs(second));
}
