// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that a generator of hand-given ticks holds in <see cref="PickedTicks"/> what it last picked.</summary>
public sealed class PickedTicksPropertyTests
{
    /// <summary>The furthest a tick or an end of a view is from zero.</summary>
    private const int Reach = 20;

    /// <summary>The most ticks or views in one run.</summary>
    private const int Most = 6;

    /// <summary>The length of the axis in pixels.</summary>
    private const float Length = 400;

    /// <summary>Checks each view replaces the ticks with those inside it, and that earlier ticks are not changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Regenerate_ReplacesTheTicks()
    {
        var position = Gen.Int[-Reach, Reach];
        var input = Gen.Select(position.Array[0, Most], Gen.Select(position, position, Drawn.Of).Array[1, Most], Drawn.Of);

        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle();
        var checks = PropertyCheck.Holds(input, run =>
        {
            var (positions, views) = run;
            var ticks = Array.ConvertAll(positions, static value => Tick.Major(value, "tick"));
            var numbers = new NumericManual(ticks);
            var dates = new DateTimeManual(ticks);
            var none = numbers.Ticks.Length == 0 && PickedTicks.None.Ticks.Length == 0;
            return none && Array.TrueForAll(views, view =>
            {
                var range = new CoordinateRange(Math.Min(view.First, view.Second), Math.Max(view.First, view.Second));
                var before = numbers.Ticks;
                var held = before.Length;
                numbers.Regenerate(range, Edge.Bottom, new(Length), paint, style);
                dates.Regenerate(range, Edge.Bottom, new(Length), paint, style);
                var inside = Array.FindAll(ticks, tick => range.Contains(tick.Position));
                return before.Length == held && Same(numbers.Ticks, inside) && Same(dates.Ticks, inside);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares the positions of two sets of ticks.</summary>
    /// <param name="actual">The picked ticks.</param>
    /// <param name="expected">The expected ticks.</param>
    /// <returns>Whether they match.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Same(Tick[] actual, Tick[] expected) => actual.AsSpan().SequenceEqual(expected);
}
