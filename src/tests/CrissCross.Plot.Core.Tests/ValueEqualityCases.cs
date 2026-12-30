// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks two values are equal exactly when every part of them is the same.</summary>
internal static class ValueEqualityCases
{
    /// <summary>The largest part. Few values are used, so that parts are often the same.</summary>
    internal const int MaximumPart = 2;

    /// <summary>A distance that keeps a second part above the first.</summary>
    internal const int Above = 10;

    /// <summary>The position of the third part, which is also the number of parts before it.</summary>
    internal const int Third = 2;

    /// <summary>The position of the fourth part, which is also the number of parts before it.</summary>
    internal const int Fourth = 3;

    /// <summary>The position of the fifth part, which is also the number of parts before it.</summary>
    internal const int Fifth = 4;

    /// <summary>The position of the sixth part, which is also the number of parts before it.</summary>
    internal const int Sixth = 5;

    /// <summary>A tenth of a figure.</summary>
    internal const double Tenth = 0.1;

    /// <summary>Backs <see cref="Numbers"/>.</summary>
    private static readonly float[][] _numbers = [[0], [1], []];

    /// <summary>Backs <see cref="Paths"/>.</summary>
    private static readonly Coordinates[][] _paths = [[new(0, 0)], [new(1, 1)], []];

    /// <summary>Backs <see cref="PixelPaths"/>.</summary>
    private static readonly Pixel[][] _pixelPaths = [[new(0, 0)], [new(1, 1)], []];

    /// <summary>Backs <see cref="Rects"/>.</summary>
    private static readonly PixelRect[][] _rects = [[PixelRect.Zero], [PixelRect.NaN], []];

    /// <summary>Backs <see cref="Items"/>.</summary>
    private static readonly LegendItem[][] _items = [[new()], [new()], []];

    /// <summary>Gets lists to share between values that compare them by reference.</summary>
    internal static float[][] Numbers => [.. _numbers];

    /// <summary>Gets paths to share between values that compare them by reference.</summary>
    internal static Coordinates[][] Paths => [.. _paths];

    /// <summary>Gets pixel paths to share between values that compare them by reference.</summary>
    internal static Pixel[][] PixelPaths => [.. _pixelPaths];

    /// <summary>Gets rectangle lists to share between values that compare them by reference.</summary>
    internal static PixelRect[][] Rects => [.. _rects];

    /// <summary>Gets legend item lists to share between values that compare them by reference.</summary>
    internal static LegendItem[][] Items => [.. _items];

    /// <summary>Checks a type is equal exactly when the parts it was made from are the same.</summary>
    /// <typeparam name="T">The type to check.</typeparam>
    /// <param name="count">The number of parts.</param>
    /// <param name="create">Makes a value from its parts.</param>
    /// <param name="equal">The equality operator.</param>
    /// <param name="different">The inequality operator.</param>
    /// <param name="largestLast">The largest last part, which is 1 when that part is a yes or no.</param>
    /// <returns>The number of pairs checked.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long Compares<T>(int count, Func<int[], T> create, Func<T, T, bool> equal, Func<T, T, bool> different, int largestLast = MaximumPart)
        where T : IEquatable<T> =>
        PropertyCheck.Holds(Pairs(count), pair =>
        {
            pair.First[count - 1] = Math.Min(pair.First[count - 1], largestLast);
            pair.Second[count - 1] = Math.Min(pair.Second[count - 1], largestLast);
            var expected = pair.First.AsSpan().SequenceEqual(pair.Second);
            var first = create(pair.First);
            var second = create(pair.Second);
            return first.Equals(second) == expected
                && first.Equals((object)second) == expected
                && equal(first, second) == expected
                && different(first, second) != expected
                && !first.Equals("another type")
                && (!expected || first.GetHashCode() == second.GetHashCode());
        });

    /// <summary>Makes two sets of parts. The second is a copy of the first a third of the time, and differs in one part another third of the time.</summary>
    /// <param name="count">The number of parts.</param>
    /// <returns>The generator.</returns>
    internal static Gen<Drawn<int[], int[]>> Pairs(int count) =>
        from first in Gen.Int[0, MaximumPart].Array[count]
        from other in Gen.Int[0, MaximumPart].Array[count]
        from kind in Gen.Int[0, MaximumPart]
        from index in Gen.Int[0, count - 1]
        select Drawn.Of((int[])first.Clone(), Mix(first, other, kind, index));

    /// <summary>Makes the second set of parts.</summary>
    /// <param name="first">The first set.</param>
    /// <param name="other">Unrelated parts.</param>
    /// <param name="kind">Zero for a copy, one for a copy with one part changed, and two for unrelated parts.</param>
    /// <param name="index">The part to change.</param>
    /// <returns>The second set.</returns>
    internal static int[] Mix(int[] first, int[] other, int kind, int index)
    {
        var second = (int[])(kind > 1 ? other : first).Clone();
        if (kind == 1)
        {
            second[index] = other[index];
        }

        return second;
    }

    /// <summary>Makes growing limits.</summary>
    /// <param name="parts">The four limits.</param>
    /// <returns>The limits.</returns>
    internal static ExpandingAxisLimits CreateExpanding(int[] parts)
    {
        ExpandingAxisLimits limits = new();
        limits = limits.WithX(parts[0], parts[1]);
        limits = limits.WithY(parts[Third], parts[Fourth]);
        return limits;
    }

    /// <summary>Makes limits around two points.</summary>
    /// <param name="parts">The three smallest limits, then how far each largest one is above a fixed value.</param>
    /// <returns>The limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static AxisLimits3d CreateLimits3d(int[] parts) => AxisLimits3d.FromPoints(
        [new(parts[0], parts[1], parts[Third]), new(parts[Fourth] + Above, parts[Fifth] + Above, parts[Sixth] + Above)]);

    /// <summary>Makes a price.</summary>
    /// <param name="parts">The opening price, closing price, day and length.</param>
    /// <returns>The price.</returns>
    internal static OHLC CreatePrice(int[] parts) => new(
        parts[0],
        Above,
        -Above,
        parts[1],
        DateTime.UnixEpoch.AddDays(parts[Third]),
        TimeSpan.FromDays(parts[Fourth]));

    /// <summary>Makes measured text.</summary>
    /// <param name="parts">The five parts.</param>
    /// <returns>The measurement.</returns>
    internal static MeasuredText CreateText(int[] parts) => new()
    {
        Size = new(parts[0], 1F),
        LineHeight = parts[1],
        LineWidths = Numbers[parts[Third]],
        VerticalOffset = parts[Fourth],
        Bottom = parts[Fifth],
    };

    /// <summary>Makes a legend layout.</summary>
    /// <param name="parts">The four parts.</param>
    /// <returns>The layout.</returns>
    internal static LegendLayout CreateLegend(int[] parts) => new()
    {
        LegendItems = Items[parts[0]],
        LegendRect = new(parts[1], 1F),
        LabelRects = Rects[parts[Third]],
        SymbolRects = Rects[parts[Fourth]],
    };
}
