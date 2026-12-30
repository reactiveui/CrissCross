// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.AxisRules;
using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.TimeUnits;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.AxisAndPanelCases;
using static CrissCross.Plot.Core.Tests.AxisRuleCases;
using static CrissCross.Plot.Core.Tests.DateTickCases;
using static CrissCross.Plot.Core.Tests.SharedBranchContractCases;
using static CrissCross.Plot.Core.Tests.SharedTailContractCases;
using static CrissCross.Plot.Core.Tests.SnapCases;
using static CrissCross.Plot.Core.Tests.TickCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Tick</c>.</summary>
public sealed class TickPropertyTests
{
    /// <summary>Checks minor ticks between decades are spaced by the logarithm, and nothing is made for an empty view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LogMinorTicks_FollowTheLogarithm()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-Decade, Decade], Gen.Int[0, Decade], Gen.Int[1, AxisAndPanelCases.Maximum], Drawn.Of), static input =>
        {
            var (start, span, perDecade) = input;
            var generator = new LogDecadeMinorTickGenerator { TicksPerDecade = perDecade };
            CoordinateRange view = new(start, start + span);
            var ticks = new List<double>(generator.GetMinorTicks([], view));
            var expected = span == 0 ? 0 : (span + 1) * (perDecade - 1);
            if (ticks.Count != expected)
            {
                return false;
            }

            for (var i = 0; i < ticks.Count; i++)
            {
                var place = start + (i / (perDecade - 1)) + Math.Log10((double)(((i % (perDecade - 1)) + 1) * Decade) / perDecade);
                if (Math.Abs(ticks[i] - place) > AxisAndPanelCases.Tolerance)
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
        var none = new LogDecadeMinorTickGenerator { TicksPerDecade = 0 };
        CoordinateRange oneDecade = new(0, 1);
        await Assert.That(() => none.GetMinorTicks([], oneDecade)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks a date axis takes only date tick choosers, and converts dates with them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateAxis_NeedsADateTickChooser()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, AxisAndPanelCases.Days], static day =>
        {
            var axis = new DateTimeXAxis();
            var chooser = new DateTimeAutomatic();
            axis.TickGenerator = chooser;
            var converted = 0;
            var same = true;
            foreach (var value in axis.ConvertToCoordinateSpace([DateTime.FromOADate(day)]))
            {
                converted++;
                same &= value.CompareTo(day) == 0;
            }

            var refused = false;
            try
            {
                axis.TickGenerator = new NumericAutomatic();
            }
            catch (ArgumentException)
            {
                refused = true;
            }

            return axis.Edge == Edge.Bottom && ReferenceEquals(axis.TickGenerator, chooser) && converted == 1 && same && refused;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a new view snaps to the ticks, except at a locked edge.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapRules_EndOnTicks()
    {
        var checks = PropertyCheck.HoldsForSlowRule(SnapViews, static input =>
        {
            var (view, locksStart, locksEnd) = input;
            using var plot = AxisRuleCases.Open(view.First, view.Second, hasTicks: true);
            plot.Axes.Rules.Add(new SnapToTicksX(plot.Axes.Bottom));
            plot.Axes.Rules.Add(new SnapToTicksY(plot.Axes.Left));
            if (locksStart)
            {
                plot.Axes.Rules.Add(new LockedLeft(plot.Axes.Bottom, view.First.Value1));
                plot.Axes.Rules.Add(new LockedBottom(plot.Axes.Left, view.Second.Value1));
            }

            if (locksEnd)
            {
                plot.Axes.Rules.Add(new LockedRight(plot.Axes.Bottom, view.First.Value2));
                plot.Axes.Rules.Add(new LockedTop(plot.Axes.Left, view.Second.Value2));
            }

            plot.Axes.SetLimits(view.Third.Value1, view.Third.Value2, view.Fourth.Value1, view.Fourth.Value2);
            plot.DrawLayout();
            return Snaps(plot.Axes.Bottom, view.First, view.Third, locksStart, locksEnd) && Snaps(plot.Axes.Left, view.Second, view.Fourth, locksStart, locksEnd);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks fixed date ticks step from their start, with minor ticks between, up to their cap.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task FixedDateTicks_StepFromTheirStart()
    {
        var checks = PropertyCheck.Holds(Gen.Select(DateTickCases.SampleDates, Gen.Int[0, 100], Gen.Int[1, 5], Gen.Int[1, 7], Gen.Int[0, 3], Drawn.Of), static input =>
        {
            var (date, days, per, minorPer, options) = input;
            var start = options == LabelKinds ? Midnight(date) : date;
            var end = start.AddDays(days);
            var view = new CoordinateRange(start.ToOADate(), end.ToOADate());
            var ownStart = options == 1;
            var minorless = options == Either;
            DateTimeFixedInterval generator = new(new Day(), per, minorless ? null : new Hour(), minorPer * DateTickCases.Most);
            if (ownStart)
            {
                generator.GetIntervalStartFunc = static date => new(Midnight(date.DateTime), date.Offset);
            }

            using var paint = Paint.NewDisposablePaint();
            generator.Regenerate(view, Edge.Bottom, new(MostTicks), paint, new());
            var from = DateTime.FromOADate(view.Min);
            var first = ownStart ? Midnight(from) : from.AddDays(-per);
            var last = DateTime.FromOADate(view.Max).AddDays(1);
            List<Tick> expected = [];
            HashSet<DateTime> major = [];
            for (var next = first; next <= last; next = next.AddDays(per))
            {
                _ = major.Add(next);
                expected.Add(new(next.ToOADate(), DateLabels.Format(new(next, TimeSpan.Zero), "d"), true));
            }

            for (var next = first; !minorless && next <= last; next = next.AddHours(minorPer * DateTickCases.Most))
            {
                if (!major.Contains(next))
                {
                    expected.Add(new(next.ToOADate(), DateLabels.Format(new(next, TimeSpan.Zero), "d"), false));
                }
            }

            _ = expected.RemoveAll(tick => !view.Contains(tick.Position));
            return generator.Ticks.AsSpan().SequenceEqual(expected.ToArray());
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the cap on fixed date ticks counts major and minor ticks together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task FixedDateTicks_StopAtTheirCap()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, DateTickCases.Most], Gen.Int[1, DateTickCases.Most], Drawn.Of), static input =>
        {
            var (days, cap) = input;
            var start = Midnight(LeapYear);
            var view = new CoordinateRange(start.AddDays(-DateTickCases.Most).ToOADate(), start.AddDays(days + DateTickCases.Most).ToOADate());
            DateTimeFixedInterval generator = new(new Day(), 1, new Hour(), 1) { MaxTickCount = cap, GetIntervalStartFunc = static _ => Midnight(LeapYear) };
            using var paint = Paint.NewDisposablePaint();
            generator.Regenerate(view, Edge.Bottom, new(MostTicks), paint, new());
            var majors = Math.Min(cap, days + DateTickCases.Most + 1 + 1);
            var count = 0;
            foreach (var tick in generator.Ticks)
            {
                count += tick.IsMajor ? 1 : 0;
            }

            return count == majors && generator.Ticks.Length == cap;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks date ticks set by hand are kept at their dates, and dates become axis numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ManualDateTicks_SitAtTheirDates()
    {
        var checks = PropertyCheck.Holds(Gen.Select(DateTickCases.SampleDates.Array[1, DateTickCases.Most], Gen.Int[0, DateTickCases.Most], Drawn.Of), static input =>
        {
            var (dates, extra) = input;
            var labels = new string[dates.Length];
            var numbers = new double[dates.Length];
            for (var index = 0; index < dates.Length; index++)
            {
                labels[index] = $"date {index + extra}";
                numbers[index] = dates[index].ToOADate();
            }

            DateTimeManual manual = new(dates, labels);
            CoordinateRange all = new(Midnight(LongAgo).ToOADate(), Midnight(FarAhead).ToOADate());
            using var paint = Paint.NewDisposablePaint();
            manual.Regenerate(all, Edge.Bottom, new(MostTicks), paint, new());
            var ok = manual.Ticks.Length == dates.Length;
            for (var index = 0; ok && index < dates.Length; index++)
            {
                ok = manual.Ticks[index].Equals(Tick.Major(numbers[index], labels[index]));
            }

            DateTimeManual given = new(manual.Ticks);
            given.Regenerate(all, Edge.Bottom, new(MostTicks), paint, new());
            var mismatched = false;
            try
            {
                _ = new DateTimeManual(dates, []);
            }
            catch (ArgumentException)
            {
                mismatched = true;
            }

            var absent = false;
            try
            {
                _ = manual.ConvertToCoordinateSpace(null!);
            }
            catch (ArgumentNullException)
            {
                absent = true;
            }

            double[] converted = [.. manual.ConvertToCoordinateSpace(dates)];
            double[] automatic = [.. new DateTimeAutomatic().ConvertToCoordinateSpace(dates)];
            return ok && mismatched && absent && given.Ticks.AsSpan().SequenceEqual(manual.Ticks)
                && converted.AsSpan().SequenceEqual(numbers) && automatic.AsSpan().SequenceEqual(numbers);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a locked end stays where it is while the ticks round the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnappingToTicks_LeavesLockedEnds()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Int[0, 3], Drawn.Of), static input =>
        {
            var (first, next, which) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            var held = Math.Min(first.First, first.Second) + (1 / LimitCases.Half);
            var across = which < (int)LimitCases.Half;
            axes.SetLimits(first.First, first.Second, first.First, first.Second);
            axes.Rules.Add(which switch
            {
                0 => new LockedLeft(axes.Bottom, held),
                1 => new LockedRight(axes.Bottom, held),
                LimitCases.Third => new LockedBottom(axes.Left, held),
                _ => new LockedTop(axes.Left, held),
            });
            axes.Rules.Add(across ? new SnapToTicksX(axes.Bottom) : new SnapToTicksY(axes.Left));
            _ = plot.GetImage(LimitCases.Width, LimitCases.Height);
            axes.SetLimits(next.First, next.Second, next.First, next.Second);
            _ = plot.GetImage(LimitCases.Width, LimitCases.Height);
            var limits = axes.GetLimits();
            var end = which switch
            {
                0 => limits.Left,
                1 => limits.Right,
                LimitCases.Third => limits.Bottom,
                _ => limits.Top,
            };
            return LimitCases.Near(end, held);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks ticks and pixel paths are equal exactly when their parts are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TicksAndPaths_CompareByTheirParts()
    {
        var number = Gen.Int[0, 2];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, Gen.Bool, number, number, Gen.Bool, Drawn.Of), static input =>
        {
            var (at, label, major, otherAt, otherLabel, otherMajor) = input;
            var tick = new Tick(at, label.ToString(CultureInfo.InvariantCulture), major);
            var other = new Tick(otherAt, otherLabel.ToString(CultureInfo.InvariantCulture), otherMajor);
            var same = Drawn.Of(at, label, major) == Drawn.Of(otherAt, otherLabel, otherMajor);
            var equal = (tick == other) == same && (tick != other) != same && tick.Equals((object)other) == same
                && (!same || tick.GetHashCode() == other.GetHashCode());

            var pixels = new Pixel[] { new(at, label) };
            var closed = PixelPath.Closed(pixels);
            var open = PixelPath.Open(pixels);
            var copied = PixelPath.Closed((IEnumerable<Pixel>)pixels);
            var paths = closed == PixelPath.Closed(pixels) && closed != open && closed != copied && !closed.Equals((object)open)
                && closed.GetHashCode() == PixelPath.Closed(pixels).GetHashCode() && !PixelPath.Open((IEnumerable<Pixel>)pixels).Close;
            var named = Tick.Major(at, "major") is { IsMajor: true } && Tick.Minor(at) is { IsMajor: false, Label: "" }
                && new Tick(at, "plain").IsMajor;
            return equal && paths && named && copied.Pixels.SequenceEqual(pixels);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks tick makers cope with views far wider or narrower than their units.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task TickMakers_CopeWithExtremeViews()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedBranchContractCases.Most], static size =>
        {
            using var paint = Paint.NewDisposablePaint();
            DateTimeAutomatic dates = new();
            dates.Regenerate(new(0, size * Centuries), Edge.Bottom, new(SharedBranchContractCases.Side), paint, new());
            var wide = dates.Ticks;
            dates.Regenerate(new(0, size * Instant), Edge.Bottom, new(SharedBranchContractCases.Side), paint, new());

            NumericAutomatic numbers = new() { MinorTickGenerator = new LazyMinorTicks() };
            numbers.Regenerate(new(0, size), Edge.Bottom, new(SharedBranchContractCases.Side), paint, new());
            return wide is not null && numbers.Ticks.Length > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks tick snapping copes with too few ticks, ticks in one place and steps that never settle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TickSnapping_CopesWithAwkwardTicks()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedTailContractCases.Most], static size =>
        {
            var one = Snap(size, static (_, _) => [Tick.Major(0, "0")]);
            var same = Snap(size, static (_, _) => [Tick.Major(0, "a"), Tick.Major(0, "b")]);
            var restless = Snap(size, static (call, _) => [Tick.Major(0, "0"), Tick.Major(call * SharedTailContractCases.Side, "1")]);
            return one == new CoordinateRange(0, size + 1) && same == new CoordinateRange(0, size + 1) && restless != new CoordinateRange(0, size + 1);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks one snap gives the range found by searching the ticks, with locks and corrections.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Snapping_FindsTheTicksASearchFinds()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(SnapCases.Moves, Gen.Bool, Gen.Bool, Gen.Int[1, 4], Drawn.Of), static input =>
        {
            var ((before, after), startLocked, endLocked, coarse) = input;
            if (Math.Abs(after.First - after.Second) <= 0)
            {
                return true;
            }

            using var plot = new Plot();
            plot.Axes.SetLimitsX(before.First, before.Second);
            plot.RenderInMemory(SnapCases.Side, SnapCases.Side);
            plot.Axes.Bottom.TickGenerator = new SteppedTicks(coarse);
            plot.Axes.SetLimitsX(after.First, after.Second);
            using var surface = Drawing.CreateSurface(SnapCases.Side, SnapCases.Side);
            using RenderPack pack = new(plot, new(0, SnapCases.Side, SnapCases.Side, 0), surface.Canvas);
            TickSnapping.Snap(pack, plot.Axes.Bottom, SnapCases.Side, startLocked, endLocked);
            var actual = plot.Axes.Bottom.Range;
            var expected = SnapCases.Model(before, after, startLocked, endLocked, coarse);
            return SnapCases.Near(actual.Value1, expected.First) && SnapCases.Near(actual.Value2, expected.Second);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks evenly spaced minor ticks divide each step, including the one before the first major tick.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EvenMinorTicks_DivideEachStep()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[-TickCases.Most, TickCases.Most],
            Gen.Int[1, TickCases.Most],
            Gen.Int[0, TickCases.Most],
            Gen.Int[1, TickCases.Ten],
            Gen.Int[-TickCases.Most, TickCases.Most],
            Drawn.Of),
            static input =>
        {
            var (first, step, more, divisions, shift) = input;
            var majors = TickCases.Steps(first, step, more);
            CoordinateRange view = new(first + shift - ((double)step / TickCases.Half), first + shift + (step * more));
            EvenlySpacedMinorTickGenerator generator = new(divisions);
            List<double> expected = [];
            for (var major = -1; majors.Length >= 2 && major < majors.Length; major++)
            {
                var from = major < 0 ? majors[0] - step : majors[major];
                for (var part = 1; part < divisions; part++)
                {
                    var position = from + ((double)step / divisions * part);
                    if (!view.Contains(position))
                    {
                        continue;
                    }

                    expected.Add(position);
                }
            }

            return Match([.. generator.GetMinorTicks(majors, view)], expected, TickCases.Close);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
