// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using static CrissCross.Plot.Core.Tests.DrawnPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the snapping of an axis to its ticks.</summary>
public sealed class TickSnappingTests
{
    /// <summary>Only a lock at the start of the axis.</summary>
    private static readonly AxisLocks _startOnly = new(false, true, false);

    /// <summary>Only a lock at the end of the axis.</summary>
    private static readonly AxisLocks _endOnly = new(false, false, true);

    /// <summary>Only a lock of the whole axis.</summary>
    private static readonly AxisLocks _wholeOnly = new(true, false, false);

    /// <summary>The rules that name an axis lock it, and rules of other axes do not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindLocks_CountsOnlyTheRulesOfTheAxis()
    {
        using var plot = new Plot();
        var x = plot.Axes.Bottom;
        var y = plot.Axes.Left;
        List<IAxisRule> start = [new LockedLeft(x, 0), new LockedBottom(y, 0)];
        List<IAxisRule> end = [new LockedRight(x, 0), new LockedTop(y, 0)];
        List<IAxisRule> whole = [new LockedHorizontal(x, 0, 1), new LockedVertical(y, 0, 1)];

        using (Assert.Multiple())
        {
            await Assert.That(TickSnapping.FindLocks(start, x)).IsEqualTo(_startOnly);
            await Assert.That(TickSnapping.FindLocks(start, y)).IsEqualTo(_startOnly);
            await Assert.That(TickSnapping.FindLocks(end, x)).IsEqualTo(_endOnly);
            await Assert.That(TickSnapping.FindLocks(end, y)).IsEqualTo(_endOnly);
            await Assert.That(TickSnapping.FindLocks(whole, x)).IsEqualTo(_wholeOnly);
            await Assert.That(TickSnapping.FindLocks(whole, y)).IsEqualTo(_wholeOnly);
            await Assert.That(TickSnapping.FindLocks(start, plot.Axes.Top)).IsEqualTo(default(AxisLocks));
        }
    }

    /// <summary>A view whose start moves far and whose end moves little is a new view, not a pan to hold back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetSnappedRange_MovesWhenTheStartMovesFarAndTheEndLittle()
    {
        // A reversed axis: the start moves twenty units and the end two, with a tick every five.
        const double OldStart = -28;
        const double OldEnd = -49;
        const double NewStart = -8;
        const double NewEnd = -47;
        const double FirstTick = -10;
        const double LastTick = -45;
        const double Step = -5;
        CoordinateRange before = new(OldStart, OldEnd);
        CoordinateRange after = new(NewStart, NewEnd);
        TickSnapping.TickSpan ticks = new(FirstTick, LastTick, Step);
        CoordinateRange expected = new(FirstTick - Step, LastTick);

        await Assert.That(TickSnapping.GetSnappedRange(before, after, ticks)).IsEqualTo(expected);
    }

    /// <summary>Zooming from a tick step of the old view to one whose ends sit on finer ticks still ends on drawn ticks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapAfterLayout_SettlesOnTheFinalTicks()
    {
        const int Figure = 158;
        const double Low = 0.05;
        const double High = 15.5;
        using var plot = new Plot();
        _ = plot.Add.Marker(0, 0);
        plot.Axes.Rules.Add(new SnapToTicksY(plot.Axes.Left));
        plot.Axes.SetLimits(0, 1, 0, 1);
        _ = plot.GetImage(Figure, Figure);
        plot.Axes.SetLimits(0, 1, Low, High);
        _ = plot.GetImage(Figure, Figure);
        List<double> ticks = [];
        foreach (var tick in plot.Axes.Left.TickGenerator.Ticks)
        {
            if (tick.IsMajor)
            {
                ticks.Add(tick.Position);
            }
        }

        await Assert.That(ticks).Contains(plot.Axes.Left.Range.Value1);
        await Assert.That(ticks).Contains(plot.Axes.Left.Range.Value2);
    }

    /// <summary>An axis locked as a whole is not snapped, and one with no lock is.</summary>
    /// <param name="locked">Whether the axis is locked.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task SnapAfterLayout_HonorsAWholeLock(bool locked)
    {
        const double Untidy = 0.37;
        const double UntidyEnd = 7.13;
        using var plot = Draw();
        using var surface = Drawing.CreateSurface(Side, Side);
        plot.Axes.SetLimits(Untidy, UntidyEnd, 0, End);
        if (locked)
        {
            plot.Axes.Rules.Add(new LockedHorizontal(plot.Axes.Bottom, 0, 1));
        }

        using var rp = new RenderPack(plot, new(0, Side, Side, 0), surface.Canvas);

        TickSnapping.SnapAfterLayout(rp, false, plot.Axes.Bottom, Side);

        await Assert.That(plot.Axes.Bottom.Min.CompareTo(Untidy) == 0).IsEqualTo(locked);
    }
}
