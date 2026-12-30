// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks numeric tick positions against plain models of how they are spaced.</summary>
internal static class TickCases
{
    /// <summary>The base of the decimal system.</summary>
    internal const int Ten = 10;

    /// <summary>The largest generated count.</summary>
    internal const int Most = 12;

    /// <summary>The divisor that halves.</summary>
    internal const int Half = 2;

    /// <summary>The divisor that quarters.</summary>
    internal const int Quarter = 4;

    /// <summary>How near a whole number a tick counts as one.</summary>
    internal const double Hundredth = 0.01;

    /// <summary>The divisor that takes a fifth.</summary>
    internal const int Fifth = 5;

    /// <summary>The round spacings in each power of ten.</summary>
    internal const int Series = 3;

    /// <summary>The ticks beyond the major ones that the log minor ticks allow for.</summary>
    internal const int Margin = 3;

    /// <summary>The most ticks the spacing calculator makes unless told.</summary>
    internal const int UsualCap = 1000;

    /// <summary>How far inside a decade a view starts to leave it partly seen.</summary>
    internal const double PartOfADecade = 0.25;

    /// <summary>The error allowed where rounding builds up, as a share of a spacing.</summary>
    internal const double Close = 1e-6;

    /// <summary>The most spacings tried, far finer than any label allows.</summary>
    internal const int Depth = 40;

    /// <summary>The longest labels counted as small.</summary>
    internal const double SmallLabel = 10;

    /// <summary>The longest labels counted as middling.</summary>
    internal const double MiddleLabel = 25;

    /// <summary>The room a small label needs, as a multiple of its length.</summary>
    internal const double SmallRoom = 2;

    /// <summary>The room a middling label needs.</summary>
    internal const double MiddleRoom = 1.5;

    /// <summary>The room a long label needs.</summary>
    internal const double LongRoom = 1.2;

    /// <summary>The largest number shown without grouping.</summary>
    internal const double Large = 1000;

    /// <summary>The decimal places kept in a label.</summary>
    internal const int Places = 10;

    /// <summary>Generates the length of a range.</summary>
    internal static readonly Gen<double> Lengths = Gen.Int[0, Most - 1].Select(static index => Chosen[index]);

    /// <summary>Generates the length of a label, including each threshold.</summary>
    internal static readonly Gen<int> Labels = Gen.OneOf(Gen.Int[5, 40], Gen.Const(10), Gen.Const(25));

    /// <summary>Backs <see cref="Chosen"/>.</summary>
    private static readonly double[] _chosen = [0.05, 0.5, 1.0, 3.0, 7.0, 10.0, 25.0, 99.0, 100.0, 640.0, 1000.0, 12_345.0];

    /// <summary>Backs <see cref="Offsets"/>.</summary>
    private static readonly double[] _offsets = [0.0, 0.5, 0.000_000_000_001, -0.000_000_000_001];

    /// <summary>Gets lengths on either side of the powers of ten.</summary>
    internal static double[] Chosen => [.. _chosen];

    /// <summary>Gets values that are whole, halved or barely off a whole number.</summary>
    internal static double[] Offsets => [.. _offsets];

    /// <summary>Works out automatic ticks from the settings, giving longer labels more room until they fit.</summary>
    /// <param name="settings">The generator whose settings are used.</param>
    /// <param name="range">The range in view.</param>
    /// <param name="edge">The side the axis is on.</param>
    /// <param name="axis">The length of the axis.</param>
    /// <param name="paint">The paint that measures labels.</param>
    /// <param name="style">The style of the labels.</param>
    /// <returns>The ticks.</returns>
    internal static List<Tick> Automatic(NumericAutomatic settings, in CoordinateRange range, Edge edge, int axis, Paint paint, LabelStyle style)
    {
        var (positions, labels) = Fitted(settings, range, edge, axis, paint, style);
        List<Tick> ticks = [];
        List<double> kept = [];
        for (var index = 0; index < positions.Length; index++)
        {
            var position = positions[index];
            var whole = !settings.IntegerTicksOnly || Math.Abs(position - Math.Truncate(position)) < Hundredth;
            if (whole)
            {
                kept.Add(position);
            }

            if (!whole || !range.Contains(position))
            {
                continue;
            }

            ticks.Add(Tick.Major(position, labels[index]));
        }

        foreach (var minor in settings.MinorTickGenerator.GetMinorTicks([.. kept], range))
        {
            if (!range.Contains(minor))
            {
                continue;
            }

            ticks.Add(Tick.Minor(minor));
        }

        return ticks;
    }

    /// <summary>Finds tick positions whose labels fit the room allowed for them.</summary>
    /// <param name="settings">The generator whose settings are used.</param>
    /// <param name="range">The range in view.</param>
    /// <param name="edge">The side the axis is on.</param>
    /// <param name="axis">The length of the axis.</param>
    /// <param name="paint">The paint that measures labels.</param>
    /// <param name="style">The style of the labels.</param>
    /// <returns>The positions and their labels.</returns>
    internal static Drawn<double[], string[]> Fitted(NumericAutomatic settings, in CoordinateRange range, Edge edge, int axis, Paint paint, LabelStyle style)
    {
        const float LineHeight = 12;
        var room = LineHeight;
        var needed = room;
        double[] positions;
        string[] labels;

        // The ticks are placed again, with more room, until the longest label fits in the room it was given.
        do
        {
            room = needed;
            var width = Math.Max(settings.MinimumTickSpacing, room * (1 / (float)settings.TickDensity));
            if (settings.TargetTickCount is { } target)
            {
                width = (float)axis / (target + 1);
            }

            positions = new DecimalTickSpacingCalculator().GenerateTickPositions(range, new(axis), new(width));
            labels = Array.ConvertAll(positions, settings.LabelFormatter.Invoke);
            var longest = edge is Edge.Left ? style.MeasureHighestString(labels, paint).Height : style.MeasureWidestString(labels, paint).Width;
            needed = longest.Length;
        }
        while (needed > room);

        return new(positions, labels);
    }

    /// <summary>Gets major ticks a step apart.</summary>
    /// <param name="first">The first tick.</param>
    /// <param name="step">The step.</param>
    /// <param name="more">The ticks after the first.</param>
    /// <returns>The ticks.</returns>
    internal static double[] Steps(int first, int step, int more)
    {
        var ticks = new double[more + 1];
        for (var index = 0; index <= more; index++)
        {
            ticks[index] = first + (index * step);
        }

        return ticks;
    }

    /// <summary>Gets the finest of 1, a half and a fifth of each power of ten whose ticks leave room for their labels.</summary>
    /// <param name="length">The length of the range.</param>
    /// <param name="axis">The length of the axis in pixels.</param>
    /// <param name="label">The length of a label in pixels.</param>
    /// <param name="most">The most spacings tried.</param>
    /// <returns>The spacing.</returns>
    internal static double Spacing(double length, double axis, double label, int most)
    {
        var room = LongRoom;
        if (label < SmallLabel)
        {
            room = SmallRoom;
        }
        else if (label < MiddleLabel)
        {
            room = MiddleRoom;
        }

        // The logarithm to a given base rounds a whole power down, which only changes the coarsest spacing tried.
        var coarsest = Math.Pow(Ten, (int)Math.Log(length, Ten) + 1);
        var best = coarsest;
        var power = coarsest;
        for (var tried = 0; tried < Math.Min(most, Depth); tried++)
        {
            var within = tried % Series;
            var spacing = power / (within switch
            {
                0 => 1,
                1 => Half,
                _ => Fifth,
            });
            if (axis / (length / spacing) > label * room)
            {
                best = spacing;
            }

            power /= within == Series - 1 ? Ten : 1;
        }

        return best;
    }

    /// <summary>Gets whether two lists of positions agree.</summary>
    /// <param name="actual">The positions made.</param>
    /// <param name="expected">The positions wanted.</param>
    /// <param name="error">The error allowed.</param>
    /// <returns><see langword="true"/> when they are as long and each pair is close.</returns>
    internal static bool Match(double[] actual, List<double> expected, double error)
    {
        var same = actual.Length == expected.Count;
        for (var index = 0; same && index < actual.Length; index++)
        {
            same = Math.Abs(actual[index] - expected[index]) <= error;
        }

        return same;
    }

    /// <summary>Gives a minor tick beside each major tick, and one far outside any view.</summary>
    internal sealed class Outliers : IMinorTickGenerator
    {
        /// <summary>The parts of a view a tick is moved by one of.</summary>
        private const int Count = 100;

        /// <summary>Gives the ticks.</summary>
        /// <param name="majorTicks">The major ticks.</param>
        /// <param name="visibleRange">The range in view.</param>
        /// <returns>The minor ticks.</returns>
        public IEnumerable<double> GetMinorTicks(double[] majorTicks, CoordinateRange visibleRange)
        {
            var ticks = new double[majorTicks.Length + 1];
            for (var index = 0; index < majorTicks.Length; index++)
            {
                ticks[index] = majorTicks[index] + (visibleRange.Length / Count);
            }

            ticks[^1] = visibleRange.Max + visibleRange.Length + 1;
            return ticks;
        }
    }
}
