// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the spans, nearest bar and visible prices of price sources against a plain search of their bars.</summary>
internal static class PriceItemCases
{
    /// <summary>Half of a whole.</summary>
    internal const double Half = 0.5;

    /// <summary>The most bars generated.</summary>
    internal const int Most = 7;

    /// <summary>The most days from the start to a bar.</summary>
    internal const int Days = 20;

    /// <summary>The most halves of a day a bar lasts, or of a price it moves.</summary>
    internal const int Halves = 8;

    /// <summary>The widest width, in halves.</summary>
    internal const int Widths = 4;

    /// <summary>How far before and after the bars a position is looked for.</summary>
    internal const int Margin = 3;

    /// <summary>How close two positions are to count as the same.</summary>
    internal const double Close = 1e-7;

    /// <summary>The first day.</summary>
    internal static readonly DateTime SampleStart = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>The bars: the day they start, how long they last, and their lowest price and range.</summary>
    internal static readonly Gen<Drawn<int, int, int, int>[]> Bars =
        Gen.Select(Gen.Int[0, Days], Gen.Int[0, Halves], Gen.Int[-Halves, Halves], Gen.Int[0, Halves], Drawn.Of).Array[0, Most];

    /// <summary>A position to look at and the width of a view from it, in halves from the first bar.</summary>
    internal static readonly Gen<Drawn<int, int>> SampleView = Gen.Select(Gen.Int[-Margin * 2, (Days + Margin) * 2], Gen.Int[0, Days], Drawn.Of);

    /// <summary>Makes bars from whole numbers.</summary>
    /// <param name="made">The numbers.</param>
    /// <returns>The bars.</returns>
    internal static OHLC[] Make(Drawn<int, int, int, int>[] made)
    {
        var bars = new OHLC[made.Length];
        for (var index = 0; index < bars.Length; index++)
        {
            var (day, length, low, range) = made[index];
            bars[index] = new(low, low + range, low, low + range, SampleStart.AddDays(day), TimeSpan.FromDays(length * Half));
        }

        return bars;
    }

    /// <summary>Gets the time of the first day.</summary>
    /// <param name="bars">The bars.</param>
    /// <returns>The position of the first day, or nought without bars.</returns>
    internal static double Start(OHLC[] bars) =>
        bars.Length == 0 ? 0 : NumericConversion.ToNumber(SampleStart);

    /// <summary>Gets the center of a bar.</summary>
    /// <param name="bars">The bars.</param>
    /// <param name="index">The bar.</param>
    /// <param name="sequential">Whether bars sit at their places in the list.</param>
    /// <returns>The center.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double Center(OHLC[] bars, int index, bool sequential) =>
        sequential ? index : NumericConversion.ToNumber(bars[index].DateTime);

    /// <summary>Gets how far a bar is from a position.</summary>
    /// <param name="bars">The bars.</param>
    /// <param name="index">The bar.</param>
    /// <param name="sequential">Whether bars sit at their places in the list.</param>
    /// <param name="x">The position.</param>
    /// <returns>The distance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double Distance(OHLC[] bars, int index, bool sequential, double x) => Math.Abs(Center(bars, index, sequential) - x);

    /// <summary>Gets the span of a bar.</summary>
    /// <param name="bars">The bars.</param>
    /// <param name="index">The bar.</param>
    /// <param name="sequential">Whether bars sit at their places in the list.</param>
    /// <param name="width">The share of the bar's own length it covers.</param>
    /// <returns>The left and right edges.</returns>
    internal static Drawn<double, double> Span(OHLC[] bars, int index, bool sequential, double width)
    {
        var half = (sequential ? 1 : bars[index].TimeSpan.TotalDays) * width * Half;
        var center = Center(bars, index, sequential);
        return new(center - half, center + half);
    }

    /// <summary>Gets the edges round every bar.</summary>
    /// <param name="bars">The bars, of which there is at least one.</param>
    /// <param name="sequential">Whether bars sit at their places in the list.</param>
    /// <returns>The edges.</returns>
    internal static Drawn<double, double, double, double> Cover(OHLC[] bars, bool sequential)
    {
        var left = double.PositiveInfinity;
        var right = double.NegativeInfinity;
        var bottom = double.PositiveInfinity;
        var top = double.NegativeInfinity;
        for (var index = 0; index < bars.Length; index++)
        {
            // Bars in a row each take one whole place, however long they lasted.
            var span = Span(bars, index, sequential, 1);
            left = Math.Min(left, span.First);
            right = Math.Max(right, span.Second);
            bottom = Math.Min(bottom, bars[index].Low);
            top = Math.Max(top, bars[index].High);
        }

        return new(left, right, bottom, top);
    }

    /// <summary>Gets whether two positions are the same but for rounding.</summary>
    /// <param name="first">One position.</param>
    /// <param name="second">The other.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Near(double first, double second) => Math.Abs(first - second) <= Close * Math.Max(1, Math.Abs(second));
}
