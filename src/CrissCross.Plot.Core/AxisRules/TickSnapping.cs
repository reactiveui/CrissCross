// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AxisRules;

/// <summary>Moves the ends of an axis to its major ticks after the view changes.</summary>
internal static class TickSnapping
{
    /// <summary>The fewest ticks that show the distance between ticks.</summary>
    private const int MinimumTicks = 2;

    /// <summary>The most times to correct a range whose ticks keep changing.</summary>
    private const int MaximumCorrections = 4;

    /// <summary>The most times to widen a range that correcting did not settle.</summary>
    private const int MaximumWidenings = 8;

    /// <summary>The part of a tick interval that rounding may put between a coordinate and a whole interval.</summary>
    private const double OnTickTolerance = 1e-6;

    /// <summary>The digits of a tick interval kept when rounding tick positions.</summary>
    private const int SignificantDigits = 9;

    /// <summary>The most decimal places a number can be rounded to.</summary>
    private const int MaximumRoundingDigits = 15;

    /// <summary>The part of a tick interval that a pan must cover before the view moves.</summary>
    private const double PanThreshold = 0.5;

    /// <summary>The rounding error allowed when comparing coordinates.</summary>
    private const double Tolerance = 1e-12;

    /// <summary>Snaps an axis whose limits differ from the last render.</summary>
    /// <param name="rp">The render.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="length">The length of the axis, in pixels.</param>
    /// <param name="startLocked">Whether the start of the axis must stay where it was.</param>
    /// <param name="endLocked">Whether the end of the axis must stay where it was.</param>
    internal static void Snap(RenderPack rp, IAxis axis, float length, bool startLocked, bool endLocked)
    {
        var before = rp.Plot.LastRender.AxisLimitsByAxis[axis];

        // The axis keeps changing its range object, so what was asked for is copied.
        CoordinateRange after = new(axis.Range.Value1, axis.Range.Value2);
        if (IsClose(after.Value1, before.Value1) && IsClose(after.Value2, before.Value2))
        {
            KeepSnapped(rp, axis, length, new(before, after, new(false, startLocked, endLocked)));
            return;
        }

        if (!TryGetTicks(rp, axis, length, after.IsInverted, out var ticks))
        {
            return;
        }

        var snapped = GetSnappedRange(before, after, ticks);
        if (snapped.Equals(before))
        {
            SetRange(axis, before);
            return;
        }

        SetRange(axis, KeepLocked(before, snapped, startLocked, endLocked));
        Settle(rp, axis, length, new(before, after, new(false, startLocked, endLocked)));
    }

    /// <summary>Gets the range that ends on ticks: outside the view, or inside the old view at an end that was zoomed in.</summary>
    /// <param name="before">The range of the last render.</param>
    /// <param name="after">The range now.</param>
    /// <param name="ticks">The ticks of the range now.</param>
    /// <returns>The range.</returns>
    internal static CoordinateRange GetSnappedRange(in CoordinateRange before, in CoordinateRange after, in TickSpan ticks)
    {
        var (startMovedIn, endMovedIn) = GetMovedIn(before, after);
        var isPan = startMovedIn != endMovedIn && !IsClose(after.Value1, before.Value1) && !IsClose(after.Value2, before.Value2);

        // Both ends have to stay close. Ends that move the same way by different amounts change the length of the view,
        // and holding that back would ignore the view that was asked for.
        var held = Math.Abs(ticks.Step) * PanThreshold;
        if (isPan && Math.Abs(after.Value1 - before.Value1) < held && Math.Abs(after.Value2 - before.Value2) < held)
        {
            return before;
        }

        var start = ticks.First - ticks.Step;
        var end = ticks.Last + ticks.Step;
        var direction = Math.Sign(ticks.Step);

        // The distances are signed, so a step longer than the old view cannot jump past the place to stop.
        while (endMovedIn && (end - before.Value1) * direction >= before.Length)
        {
            end -= ticks.Step;
        }

        while (startMovedIn && (before.Value2 - start) * direction >= before.Length)
        {
            start += ticks.Step;
        }

        return new(start, end);
    }

    /// <summary>
    /// Snaps an axis after layout, once the plot has been drawn before. The rules that lock the axis are honored: an axis
    /// locked as a whole is left alone, and a locked edge stays where it was.
    /// </summary>
    /// <param name="rp">The render.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="length">The length of the axis, in pixels.</param>
    internal static void SnapAfterLayout(RenderPack rp, bool beforeLayout, IAxis axis, float length)
    {
        var rules = rp.Plot.Axes.Rules;
        if (beforeLayout || rp.Plot.LastRender.Count == 0)
        {
            return;
        }

        var locks = FindLocks(rules, axis);
        if (locks.Whole)
        {
            return;
        }

        Snap(rp, axis, length, locks.Start, locks.End);
    }

    /// <summary>Finds which parts of an axis the rules lock.</summary>
    /// <param name="rules">The rules of the plot.</param>
    /// <param name="axis">The axis.</param>
    /// <returns>The locked parts. The start is the left or bottom edge, and the end is the right or top edge.</returns>
    internal static AxisLocks FindLocks(List<IAxisRule> rules, IAxis axis)
    {
        AxisLocks locks = default;
        foreach (var rule in rules)
        {
            locks = rule switch
            {
                LockedHorizontal locked when locked.XAxis == axis => locks with { Whole = true },
                LockedVertical locked when locked.YAxis == axis => locks with { Whole = true },
                LockedLeft locked when locked.XAxis == axis => locks with { Start = true },
                LockedBottom locked when locked.YAxis == axis => locks with { Start = true },
                LockedRight locked when locked.XAxis == axis => locks with { End = true },
                LockedTop locked when locked.YAxis == axis => locks with { End = true },
                _ => locks,
            };
        }

        return locks;
    }

    /// <summary>
    /// Moves a snapped range until its free ends are ticks of its own tick set. A new range can change how far apart the
    /// ticks are, and the range for those ticks can change it again. Ends that keep swapping between two sets of ticks are
    /// then only moved outward, which leads to coarser ticks and settles.
    /// </summary>
    /// <param name="rp">The render.</param>
    /// <param name="axis">The axis, holding the snapped range.</param>
    /// <param name="length">The length of the axis, in pixels.</param>
    /// <param name="change">The change being snapped.</param>
    private static void Settle(RenderPack rp, IAxis axis, float length, in Change change)
    {
        for (var attempt = 0; attempt < MaximumCorrections + MaximumWidenings; attempt++)
        {
            if (!TryGetTicks(rp, axis, length, change.After.IsInverted, out var ticks))
            {
                break;
            }

            var current = axis.Range;
            if (EndsOnTicks(current, ticks, change.Locks))
            {
                return;
            }

            var next = attempt < MaximumCorrections ? GetRealignedRange(change.Before, change.After, current, ticks) : GetWidenedRange(current, ticks);
            SetRange(axis, KeepLocked(change.Before, next, change.Locks.Start, change.Locks.End));
        }

        // An axis too short to show two ticks has nothing to snap to, so it keeps the view that was asked for.
        SetRange(axis, KeepLocked(change.Before, change.After, change.Locks.Start, change.Locks.End));
    }

    /// <summary>
    /// Snaps an unmoved view again when a change of layout has changed its ticks, which happens when another axis takes more
    /// or less room for its labels. Only a view that was on the ticks of the old layout is moved.
    /// </summary>
    /// <param name="rp">The render.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="length">The length of the axis, in pixels.</param>
    /// <param name="change">The unchanged view.</param>
    private static void KeepSnapped(RenderPack rp, IAxis axis, float length, in Change change)
    {
        var drawn = rp.Plot.LastRender.DataRect;
        var previous = axis is IXAxis ? drawn.Width : drawn.Height;
        if (!IsClose(previous, length)
            && TryGetTicks(rp, axis, previous, change.After.IsInverted, out var ticks)
            && EndsOnTicks(change.After, ticks, change.Locks))
        {
            Settle(rp, axis, length, change);
        }
    }

    /// <summary>Checks the ends that are free to move are ticks.</summary>
    /// <param name="range">The range.</param>
    /// <param name="ticks">The ticks of the range.</param>
    /// <param name="locks">The ends that may not move.</param>
    /// <returns>Whether they are.</returns>
    private static bool EndsOnTicks(in CoordinateRange range, in TickSpan ticks, in AxisLocks locks) =>
        (locks.Start || IsOnTick(range.Value1, ticks)) && (locks.End || IsOnTick(range.Value2, ticks));

    /// <summary>Moves the ends of a snapped range onto ticks that have changed.</summary>
    /// <param name="before">The range of the last render.</param>
    /// <param name="after">The range before snapping.</param>
    /// <param name="snapped">The snapped range.</param>
    /// <param name="ticks">The ticks of the snapped range.</param>
    /// <returns>The range.</returns>
    private static CoordinateRange GetRealignedRange(in CoordinateRange before, in CoordinateRange after, in CoordinateRange snapped, in TickSpan ticks)
    {
        var (startMovedIn, endMovedIn) = GetMovedIn(before, after);
        return new(
            startMovedIn || IsClose(snapped.Value1, ticks.First) ? ticks.First : ticks.First - ticks.Step,
            endMovedIn || IsClose(snapped.Value2, ticks.Last) ? ticks.Last : ticks.Last + ticks.Step);
    }

    /// <summary>Moves both ends outward to the nearest ticks.</summary>
    /// <param name="range">The range.</param>
    /// <param name="ticks">The ticks of the range.</param>
    /// <returns>A range no smaller, ending on ticks.</returns>
    private static CoordinateRange GetWidenedRange(in CoordinateRange range, in TickSpan ticks) => new(
        ticks.First + (Math.Floor(((range.Value1 - ticks.First) / ticks.Step) + OnTickTolerance) * ticks.Step),
        ticks.First + (Math.Ceiling(((range.Value2 - ticks.First) / ticks.Step) - OnTickTolerance) * ticks.Step));

    /// <summary>Checks a coordinate is a whole number of tick intervals from the first tick.</summary>
    /// <param name="value">The coordinate.</param>
    /// <param name="ticks">The ticks.</param>
    /// <returns>Whether it is.</returns>
    private static bool IsOnTick(double value, in TickSpan ticks)
    {
        var intervals = Math.Round((value - ticks.First) / ticks.Step);
        return Math.Abs(value - (ticks.First + (intervals * ticks.Step))) <= Tolerance * Math.Max(Math.Abs(ticks.Step), Math.Abs(value));
    }

    /// <summary>Checks which ends moved closer to the opposite end of the old range. Neither does when the axis turns around.</summary>
    /// <param name="before">The range of the last render.</param>
    /// <param name="after">The range now.</param>
    /// <returns>Whether the start and the end moved in.</returns>
    private static MovedEnds GetMovedIn(in CoordinateRange before, in CoordinateRange after) =>
        before.IsInverted == after.IsInverted
            ? new(Math.Abs(after.Value1 - before.Value2) < before.Length, Math.Abs(after.Value2 - before.Value1) < before.Length)
            : default;

    /// <summary>Puts locked ends back.</summary>
    /// <param name="before">The range of the last render.</param>
    /// <param name="range">The new range.</param>
    /// <param name="startLocked">Whether the start is locked.</param>
    /// <param name="endLocked">Whether the end is locked.</param>
    /// <returns>The range.</returns>
    private static CoordinateRange KeepLocked(in CoordinateRange before, in CoordinateRange range, bool startLocked, bool endLocked) =>
        new(startLocked ? before.Value1 : range.Value1, endLocked ? before.Value2 : range.Value2);

    /// <summary>Sets the range of an axis, unless it has no length.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="range">The range.</param>
    private static void SetRange(IAxis axis, in CoordinateRange range)
    {
        if (IsClose(range.Value1, range.Value2))
        {
            return;
        }

        axis.Range = range;
    }

    /// <summary>Creates the ticks of an axis and finds the major ones at each end.</summary>
    /// <param name="rp">The render.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="length">The length of the axis, in pixels.</param>
    /// <param name="inverted">Whether values fall along the axis.</param>
    /// <param name="ticks">The ticks, in the direction of the axis.</param>
    /// <returns>Whether there are enough ticks.</returns>
    private static bool TryGetTicks(RenderPack rp, IAxis axis, float length, bool inverted, out TickSpan ticks)
    {
        axis.RegenerateTicks(new(length), rp.Paint);
        var positions = new List<double>();
        foreach (var tick in axis.TickGenerator.Ticks)
        {
            if (tick.IsMajor)
            {
                positions.Add(tick.Position);
            }
        }

        if (positions.Count < MinimumTicks)
        {
            ticks = default;
            return false;
        }

        positions.Sort();

        // Positions carry rounding from how they were added up, which a range built from them would keep.
        var digits = Math.Clamp(SignificantDigits - (int)Math.Floor(Math.Log10(positions[1] - positions[0])), 0, MaximumRoundingDigits);
        var step = Math.Round(positions[1] - positions[0], digits);
        var lowest = Math.Round(positions[0], digits);
        var highest = Math.Round(positions[^1], digits);
        ticks = inverted ? new(highest, lowest, -step) : new(lowest, highest, step);
        return true;
    }

    /// <summary>Compares two coordinates, allowing for rounding.</summary>
    /// <param name="first">The first coordinate.</param>
    /// <param name="second">The second coordinate.</param>
    /// <returns>Whether they are the same.</returns>
    private static bool IsClose(double first, double second) =>
        Math.Abs(first - second) <= Tolerance * Math.Max(1, Math.Max(Math.Abs(first), Math.Abs(second)));

    /// <summary>The major ticks of an axis, in the direction of the axis.</summary>
    /// <param name="First">The tick nearest the start.</param>
    /// <param name="Last">The tick nearest the end.</param>
    /// <param name="Step">The distance from one tick to the next, which is negative on a reversed axis.</param>
    internal readonly record struct TickSpan(double First, double Last, double Step);

    /// <summary>A change of an axis being snapped.</summary>
    /// <param name="Before">The range of the last render.</param>
    /// <param name="After">The range before snapping.</param>
    /// <param name="Locks">The ends that may not move.</param>
    private readonly record struct Change(CoordinateRange Before, CoordinateRange After, AxisLocks Locks);
}
