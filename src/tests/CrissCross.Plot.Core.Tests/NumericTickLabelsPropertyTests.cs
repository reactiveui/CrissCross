// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the labels kept between two sets of ticks.</summary>
public sealed class NumericTickLabelsPropertyTests
{
    /// <summary>The most positions, and the furthest from nought.</summary>
    private const int Most = 12;

    /// <summary>Gets different positions from low to high.</summary>
    private static Gen<double[]> Positions { get; } = Gen.Int[-Most, Most].Array[0, Most].Select(static values =>
    {
        SortedSet<int> sorted = [.. values];
        return Array.ConvertAll<int, double>([.. sorted], static value => value);
    });

    /// <summary>Checks only positions without a label are written, and every label is the one of its position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_WritesOnlyNewPositions()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Positions, Positions, Drawn.Of), static input =>
        {
            var (before, after) = input;
            var known = NumericTickLabels.Create(before, Write, NumericTickLabels.None, hasWidths: false);
            List<double> written = [];
            var labels = NumericTickLabels.Create(
                after,
                value =>
                {
                    written.Add(value);
                    return Write(value);
                },
                in known,
                hasWidths: false);

            return ReferenceEquals(labels.Positions, after.AsSpan().SequenceEqual(before) ? known.Positions : after)
                && labels.Widths.Length == 0
                && labels.Texts.AsSpan().SequenceEqual(Array.ConvertAll(after, Write))
                && written.ToArray().AsSpan().SequenceEqual(Array.FindAll(after, value => Array.IndexOf(before, value) < 0));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a position is found from any place at or before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MoveTo_FindsThePosition()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Positions, Gen.Int[-Most, Most], Drawn.Of), static input =>
        {
            var (positions, wanted) = input;
            var expected = Array.FindIndex(positions, position => position >= wanted);
            var place = 0;
            var found = NumericTickLabels.MoveTo(positions, wanted, ref place);
            return found == (Array.IndexOf(positions, wanted) >= 0) && place == (expected < 0 ? positions.Length : expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a known width is taken over, and that the widest label is the one that measuring them all finds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureWidest_MeasuresOnlyNewLabels()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Positions, Positions, Gen.Bool, Drawn.Of), static input =>
        {
            var (before, after, isMeasured) = input;
            using var paint = Paint.NewDisposablePaint();
            LabelStyle style = new();
            var known = NumericTickLabels.Create(before, Write, NumericTickLabels.None, hasWidths: true);
            if (isMeasured)
            {
                _ = NumericTickLabels.MeasureWidest(in known, style, paint);
            }

            var labels = NumericTickLabels.Create(after, Write, in known, hasWidths: true);
            for (var i = 0; i < after.Length; i++)
            {
                if (float.IsNaN(labels.Widths[i]) == (isMeasured && Array.IndexOf(before, after[i]) >= 0))
                {
                    return false;
                }
            }

            return ExactComparison.AreEqual(NumericTickLabels.MeasureWidest(in labels, style, paint), style.MeasureWidestString(labels.Texts, paint).Width.Length)
                && Array.TrueForAll(labels.Widths, static width => !float.IsNaN(width));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Writes a label.</summary>
    /// <param name="value">The position.</param>
    /// <returns>The label.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string Write(double value) => value.ToString(CultureInfo.InvariantCulture);
}
