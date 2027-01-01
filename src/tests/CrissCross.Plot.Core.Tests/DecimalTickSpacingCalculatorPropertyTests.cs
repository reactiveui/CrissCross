// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.TickCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DecimalTickSpacingCalculator</c>.</summary>
public sealed partial class DecimalTickSpacingCalculatorPropertyTests
{
    /// <summary>The part of a spacing by which an end may miss a multiple and still be one.</summary>
    private const double OnEnd = 1e-12;

    /// <summary>Checks an end of the range that is a tick is kept, although adding up spacings in binary can miss it.</summary>
    /// <param name="min">The start of the range.</param>
    /// <param name="max">The end of the range.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-24D, -23.65)]
    [Arguments(-0.1, 0.2)]
    [Arguments(253.8, 255D)]
    public async Task GenerateTickPositions_KeepsBothEnds(double min, double max)
    {
        const float Axis = 400;
        const float Label = 20;
        DecimalTickSpacingCalculator calculator = new();

        var ticks = calculator.GenerateTickPositions(new(min, max), new(Axis), new(Label));

        await Assert.That(ticks[0]).IsEqualTo(min).Within(OnEnd);
        await Assert.That(ticks[^1]).IsEqualTo(max).Within(OnEnd);
    }

    /// <summary>Checks a position moves onto an end of the range only when it is a hair past it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PullToEnd_MovesOnlyWhatIsAHairPastAnEnd()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Double[-1_000, 1_000], Gen.Double[1, 1_000], Gen.Double[0.01, 1], Drawn.Of), static input =>
        {
            var (min, length, away) = input;
            CoordinateRange range = new(min, min + length);
            var inside = range.Min + (range.Length * away);
            return DecimalTickSpacingCalculator.PullToEnd(Math.BitIncrement(range.Max), range).CompareTo(range.Max) == 0
                && DecimalTickSpacingCalculator.PullToEnd(Math.BitDecrement(range.Min), range).CompareTo(range.Min) == 0
                && DecimalTickSpacingCalculator.PullToEnd(range.Max + away, range).CompareTo(range.Max + away) == 0
                && DecimalTickSpacingCalculator.PullToEnd(range.Min - away, range).CompareTo(range.Min - away) == 0
                && DecimalTickSpacingCalculator.PullToEnd(inside, range).CompareTo(inside) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks ticks are the multiples of the finest round spacing whose labels still fit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DecimalSpacing_IsTheFinestRoundSpacingThatFits()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-200, 200], TickCases.Lengths, Gen.Int[20, 3000], Labels, Gen.Int[1, TickCases.Most * TickCases.Most], Drawn.Of), static input =>
        {
            var (start, length, axis, label, cap) = input;
            var min = start * length / TickCases.Ten;
            CoordinateRange range = new(min, min + length);
            var most = cap > TickCases.Most ? UsualCap : cap;
            DecimalTickSpacingCalculator calculator = new() { MaximumTickCount = most };
            var actual = calculator.GenerateTickPositions(range, new(axis), new(label));
            var spacing = Spacing(range.Length, axis, label, most);

            // Every whole number of spacings inside the range is a tick, both ends included.
            var from = range.Min - (range.Min % spacing);
            var lowest = Math.Ceiling((range.Min / spacing) - OnEnd);
            var highest = Math.Floor((range.Max / spacing) + OnEnd);
            List<double> expected = [];
            for (var index = lowest; index <= highest && expected.Count < most; index++)
            {
                expected.Add(index * spacing);
            }

            if (expected.Count < 2)
            {
                var first = expected.Count > 0 ? expected[0] : from;
                expected = [first, first + spacing];
            }

            return Match(actual, expected, spacing * TickCases.Close);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
