// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SquarePlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the snapping rules over generated inputs.</summary>
public sealed class TickSnappingPropertyTests
{
    /// <summary>The number of kinds of lock rule.</summary>
    private const int RuleKinds = 8;

    /// <summary>The smallest figure whose axes hold at least two ticks.</summary>
    private const int Smallest = 120;

    /// <summary>The smallest figure that snaps any view with two ticks or more; a smaller one may keep the view asked for.</summary>
    private const int Roomy = 250;

    /// <summary>The largest figure.</summary>
    private const int Largest = 500;

    /// <summary>The farthest end of a generated range.</summary>
    private const double Farthest = 1000;

    /// <summary>The shortest generated range.</summary>
    private const double Shortest = 0.01;

    /// <summary>The part of the distance between two ticks an end may be from a tick.</summary>
    private const double OnTick = 1e-6;

    /// <summary>
    /// Checks that after any change of view both ends of a snapped axis are major ticks of the drawn axis, unless a small
    /// pan was held back, and that drawing again moves nothing.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapAfterLayout_EndsOnTheFinalTicksAndSettles()
    {
        var ranges = Gen.Select(
            Gen.Double[-Farthest, Farthest],
            Gen.Double[Shortest, Farthest],
            Gen.Bool,
            static (start, length, inverted) => inverted ? new CoordinateRange(start + length, start) : new CoordinateRange(start, start + length));
        var scenes = Gen.Select(ranges, ranges, Gen.Int[Smallest, Largest], Drawn.Of);

        await Assert.That(PropertyCheck.HoldsForSlowRule(scenes, static scene =>
        {
            var (old, asked, side) = scene;
            using var plot = new Plot();
            _ = plot.Add.Marker(0, 0);
            plot.Axes.Rules.Add(new SnapToTicksX(plot.Axes.Bottom));
            plot.Axes.Rules.Add(new SnapToTicksY(plot.Axes.Left));
            plot.Axes.SetLimits(old.Value1, old.Value2, old.Value1, old.Value2);
            _ = plot.GetImage(side, side);
            plot.Axes.SetLimits(asked.Value1, asked.Value2, asked.Value1, asked.Value2);
            _ = plot.GetImage(side, side);
            var snapped = plot.Axes.GetLimits();
            var right = IsSnapped(plot.Axes.Bottom, old, asked, side < Roomy) && IsSnapped(plot.Axes.Left, old, asked, side < Roomy);
            _ = plot.GetImage(side, side);
            return right && plot.Axes.GetLimits().Equals(snapped);
        })).IsGreaterThan(0);
    }

    /// <summary>Checks each lock is set exactly when a rule of its kind names the axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindLocks_MatchesTheRulesOfTheAxis()
    {
        using var plot = new Plot();
        var x = plot.Axes.Bottom;
        var y = plot.Axes.Left;
        IAxisRule[] onAxis =
        [
            new LockedHorizontal(x, 0, 1), new LockedVertical(y, 0, 1), new LockedLeft(x, 0), new LockedBottom(y, 0),
            new LockedRight(x, 0), new LockedTop(y, 0), new LockedCenterX(x, 0), new LockedCenterY(y, 0),
        ];

        await Assert.That(PropertyCheck.Holds(Gen.Int[0, RuleKinds - 1].Array[0, 4], kinds =>
        {
            List<IAxisRule> rules = [];
            var present = new bool[RuleKinds];
            foreach (var kind in kinds)
            {
                rules.Add(onAxis[kind]);
                present[kind] = true;
            }

            // The kinds alternate between the horizontal and the vertical axis, so each pair is one kind of lock.
            const int whole = 0;
            const int start = 2;
            const int end = 4;
            AxisLocks onX = new(present[whole], present[start], present[end]);
            AxisLocks onY = new(present[whole + 1], present[start + 1], present[end + 1]);
            return TickSnapping.FindLocks(rules, x) == onX && TickSnapping.FindLocks(rules, y) == onY;
        })).IsGreaterThan(0);
    }

    /// <summary>Checks both axes snap to the same range when they share their ticks, their view and their length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapAfterLayout_DirectionsAgree()
    {
        var ends = Gen.Double[-40D, 40D];

        await Assert.That(PropertyCheck.HoldsForSlowRule(Gen.Select(ends, ends, Drawn.Of), static input =>
        {
            var (one, other) = input;
            using var plot = DrawSquare();
            plot.Axes.SetLimits(one, other, one, other);
            using var surface = Drawing.CreateSurface(Side, Side);
            using var rp = new RenderPack(plot, new(0, Side, Side, 0), surface.Canvas);

            TickSnapping.SnapAfterLayout(rp, false, plot.Axes.Bottom, Side);
            TickSnapping.SnapAfterLayout(rp, false, plot.Axes.Left, Side);

            return Agree(plot);
        })).IsGreaterThan(0);
    }

    /// <summary>
    /// Checks both ends of an axis are major ticks, or the axis was left at its old range, or it has no room for two ticks,
    /// or it is on a small figure that shows the range asked for.
    /// </summary>
    /// <param name="axis">The drawn axis.</param>
    /// <param name="old">The range before the change.</param>
    /// <param name="asked">The range asked for.</param>
    /// <param name="cramped">Whether the figure may be too small to snap.</param>
    /// <returns>Whether it is.</returns>
    private static bool IsSnapped(IAxis axis, in CoordinateRange old, in CoordinateRange asked, bool cramped)
    {
        var range = new CoordinateRange(axis.Range.Value1, axis.Range.Value2);
        if (range.Equals(old))
        {
            return true;
        }

        List<double> ticks = [];
        foreach (var tick in axis.TickGenerator.Ticks)
        {
            if (tick.IsMajor)
            {
                ticks.Add(tick.Position);
            }
        }

        // How many ticks fit depends on the width of the labels, and so on the font of the machine. An axis that shows
        // under two has nothing to snap to on a figure of any size.
        if (ticks.Count < 2 || (cramped && range.Equals(asked)))
        {
            return true;
        }

        ticks.Sort();
        var near = (ticks[1] - ticks[0]) * OnTick;
        return ticks.Exists(tick => Math.Abs(tick - range.Value1) <= near) && ticks.Exists(tick => Math.Abs(tick - range.Value2) <= near);
    }
}
