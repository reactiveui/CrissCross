// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="SignalSourceBase"/> over the part of a signal it is told to draw.</summary>
public sealed partial class SignalSourceBasePropertyTests
{
    /// <summary>The longest short signal.</summary>
    private const int ShortLength = 8;

    /// <summary>A length just below the size of the parts that are read again after a bad value.</summary>
    private const int LongLength = 1_020;

    /// <summary>A length over two of those parts.</summary>
    private const int LongestLength = 2_060;

    /// <summary>The most values that differ from nought.</summary>
    private const int MostChanges = 6;

    /// <summary>The largest value and offset.</summary>
    private const int Extent = 9;

    /// <summary>The size of the parts that are read again after a bad value.</summary>
    private const int PartLength = 1_024;

    /// <summary>The most parts in a signal.</summary>
    private const int MostParts = 5;

    /// <summary>The side of a picture with several values to a pixel column.</summary>
    private const int ShortSide = 200;

    /// <summary>Makes a signal of mostly nought, with a few other values, some not finite.</summary>
    private static readonly Gen<double[]> _values =
        from length in Gen.OneOf(Gen.Int[1, ShortLength], Gen.Int[LongLength, LongestLength])
        from changes in Gen.Select(
            Gen.Int[0, length - 1],
            Gen.OneOf(
                Gen.Const(double.NaN),
                Gen.Const(double.PositiveInfinity),
                Gen.Const(double.NegativeInfinity),
                Gen.Int[-Extent, Extent].Select(static value => (double)value)), Drawn.Of).Array[0, MostChanges]
        select Apply(length, changes);

    /// <summary>Checks the limits take in every finite value drawn, and no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLimits_UsesOnlyTheFiniteValuesDrawn()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_values, Gen.Int.Positive, Gen.Int.Positive, Gen.Int[-Extent, Extent], Drawn.Of), static input =>
        {
            var (values, first, second, offset) = input;
            var one = first % values.Length;
            var other = second % values.Length;
            var low = Math.Min(one, other);
            var high = Math.Max(one, other);
            ScannedSignal source = new(values) { Period = 1, MinimumIndex = low, MaximumIndex = high, XOffset = offset, YOffset = offset };
            var finite = Array.FindAll(values[low..(high + 1)], double.IsFinite);
            Array.Sort(finite);
            var bottom = finite.Length == 0 ? double.NaN : finite[0] + offset;
            var top = finite.Length == 0 ? double.NaN : finite[^1] + offset;

            var limits = source.GetLimits();

            return Exactly.Same(limits.Left, low + offset) && Exactly.Same(limits.Right, high + offset)
                && Exactly.Same(limits.Bottom, bottom) && Exactly.Same(limits.Top, top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a signal with only finite values is read once for its limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLimits_ReadsFiniteValuesOnce()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Extent, Extent].Array[1, ShortLength], static whole =>
        {
            ScannedSignal source = new(Array.ConvertAll(whole, static value => (double)value)) { Period = 1 };
            _ = source.GetLimits();
            return source.RangeReads == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks one bad value makes only its own part be read a value at a time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLimits_ReadsOnlyTheBadPartValueByValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1 + 1 + 1, MostParts], Gen.Int[0, LongLength], Drawn.Of), static input =>
        {
            var (parts, bad) = input;
            var values = new double[parts * PartLength];
            values[bad] = double.NaN;
            ScannedSignal source = new(values) { Period = 1 };
            _ = source.GetLimits();

            // One read of everything, one of each part, and one of each value in the bad part.
            return source.RangeReads <= 1 + parts + PartLength;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a last part of one value counts towards the limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLimits_TakesInALastPartOfOneValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, MostParts], Gen.Int[1, Extent], Drawn.Of), static input =>
        {
            var (parts, last) = input;
            var values = new double[(parts * PartLength) + 1];
            values[0] = double.NaN;
            values[^1] = last;
            ScannedSignal source = new(values) { Period = 1 };
            return Exactly.Same(source.GetLimits().Top, last);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a range holds the signal when it reaches a sample that is drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeContainsSignal_IsTrueWhenTheRangeReachesADrawnSample()
    {
        var index = Gen.Int[-Extent, ShortLength + Extent];
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, ShortLength], index, index, index, index, Drawn.Of), static input =>
        {
            var (length, minimum, maximum, first, second) = input;
            ScannedSignal source = new(new double[length]) { Period = 1, MinimumIndex = minimum, MaximumIndex = maximum };
            var left = Math.Min(first, second);
            var right = Math.Max(first, second);
            var expected = right >= Math.Max(0, minimum) && left <= Math.Min(length - 1, maximum);
            return source.RangeContainsSignal(left, right) == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a column enters at its left edge and leaves at its right, whichever way the axis runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelColumns_EnterOnTheLeftAndLeaveOnTheRight()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[LongLength, LongestLength], Gen.Bool, Drawn.Of), static input =>
        {
            var (length, mirrored) = input;
            var rising = new double[length];
            for (var index = 0; index < length; index++)
            {
                rising[index] = index;
            }

            using var plot = new Plot();
            plot.Axes.SetLimits(mirrored ? length : 0, mirrored ? 0 : length, 0, length);
            plot.RenderInMemory(ShortSide, ShortSide);
            SignalSourceDouble source = new(rising, 1);
            Axes axes = new() { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = plot.LastRender.DataRect };
            var column = source.GetPixelColumn(axes, ShortSide / (1 + 1 + 1));

            // A higher value is higher on the screen, which is a smaller pixel position.
            return column.HasData && (mirrored ? column.Exit > column.Enter : column.Exit < column.Enter);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes the values of a signal.</summary>
    /// <param name="length">The number of values.</param>
    /// <param name="changes">The places that are not nought.</param>
    /// <returns>The values.</returns>
    private static double[] Apply(int length, Drawn<int, double>[] changes)
    {
        var values = new double[length];
        foreach (var (place, value) in changes)
        {
            values[place] = value;
        }

        return values;
    }

    /// <summary>A signal that scans its values for each range, where a value that is not a number spoils the range.</summary>
    /// <param name="values">The values.</param>
    private sealed class ScannedSignal(double[] values) : SignalSourceBase
    {
        /// <inheritdoc/>
        public override int Length => values.Length;

        /// <summary>Gets the number of ranges read.</summary>
        public int RangeReads { get; private set; }

        /// <inheritdoc/>
        public override SignalRangeY GetLimitsY(int firstIndex, int lastIndex)
        {
            RangeReads++;
            var low = double.PositiveInfinity;
            var high = double.NegativeInfinity;
            for (var index = firstIndex; index <= lastIndex; index++)
            {
                low = Math.Min(low, values[index]);
                high = Math.Max(high, values[index]);
            }

            return new(low, high);
        }
    }
}
