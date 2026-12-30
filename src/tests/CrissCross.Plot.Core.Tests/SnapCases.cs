// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks snapping to ticks against a search over every tick.</summary>
internal static class SnapCases
{
    /// <summary>The side of a picture.</summary>
    internal const int Side = 200;

    /// <summary>The largest generated limit, in quarters.</summary>
    internal const int Far = 48;

    /// <summary>The number of quarters in one.</summary>
    internal const double Quarters = 4;

    /// <summary>The ticks a view aims to hold.</summary>
    internal const double Wanted = 4;

    /// <summary>The most times the ends are moved after the ticks change.</summary>
    internal const int Corrections = 4;

    /// <summary>The most times the ends are widened after moving them does not settle.</summary>
    internal const int Widenings = 8;

    /// <summary>The share of a step a pan must reach.</summary>
    internal const double HalfStep = 0.5;

    /// <summary>The most steps searched from one end.</summary>
    internal const int Search = 10_000;

    /// <summary>The move that keeps the start.</summary>
    internal const int Keep = 2;

    /// <summary>The move that keeps the end.</summary>
    internal const int Grow = 3;

    /// <summary>The share by which two numbers may differ and still be the same.</summary>
    internal const double Close = 1e-9;

    /// <summary>A place far enough from zero that rounding is larger there.</summary>
    internal const double Distant = 1_000_000;

    /// <summary>A move within the rounding of a number that far from zero.</summary>
    internal const double Rounding = 4e-10;

    /// <summary>Generates a view in quarters, in either direction, often sharing an end or a length with another.</summary>
    internal static readonly Gen<Drawn<double, double>> Views = Gen.Select(Gen.Int[-Far, Far], Gen.Int[1, Far], Gen.Bool, Drawn.Of)
        .Select(static Drawn<double, double> (input) => input.Third
            ? new((input.First + input.Second) / Quarters, input.First / Quarters)
            : new(input.First / Quarters, (input.First + input.Second) / Quarters));

    /// <summary>Generates a move from one view to the next: a zoom, a pan, a turn or a new view.</summary>
    internal static readonly Gen<Drawn<Drawn<double, double>, Drawn<double, double>>> Moves =
        Gen.Select(Views, Views, Gen.Int[0, 4], Gen.Int[-Far, Far], Gen.Int[-Far, Far], Drawn.Of).Select(static Drawn<Drawn<double, double>, Drawn<double, double>> (input) =>
        {
            var (before, fresh, kind, one, other) = input;
            var direction = before.First < before.Second ? 1 : -1;
            var first = direction * one / Quarters;
            var second = direction * other / Quarters;
            var after = kind switch
            {
                0 => fresh,
                1 => new(before.First + first, before.Second + first),
                Keep => new(before.First, before.Second + second),
                Grow => new(before.First + first, before.Second),
                _ => new(before.First + first, before.Second + second),
            };
            return new(before, after);
        });

    /// <summary>Sets the limits of one axis.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="across">Whether the horizontal axis is set.</param>
    /// <param name="view">The limits.</param>
    internal static void Set(Plot plot, bool across, Drawn<double, double> view)
    {
        if (across)
        {
            plot.Axes.SetLimitsX(view.First, view.Second);
            return;
        }

        plot.Axes.SetLimitsY(view.First, view.Second);
    }

    /// <summary>Gets the step between ticks, which widens with the view.</summary>
    /// <param name="length">The length of the view.</param>
    /// <param name="coarse">Widens every step.</param>
    /// <returns>A power of two.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static double Step(double length, int coarse) => Math.Pow(HalfStep * Wanted, Math.Ceiling(Math.Log2(length * coarse / Wanted)));

    /// <summary>Finds the ticks of a view by trying every one near it.</summary>
    /// <param name="view">The view.</param>
    /// <param name="inverted">Whether values fall along the axis.</param>
    /// <param name="coarse">Widens every step.</param>
    /// <returns>The first tick, the last and the signed step, or null with fewer than two ticks.</returns>
    internal static Drawn<double, double, double>? Ticks(Drawn<double, double> view, bool inverted, int coarse)
    {
        var step = Step(Math.Abs(view.Second - view.First), coarse);
        var low = Math.Min(view.First, view.Second);
        var high = Math.Max(view.First, view.Second);
        var lowest = Math.Ceiling(low / step) * step;
        var highest = Math.Floor(high / step) * step;
        if (highest - lowest < step)
        {
            return null;
        }

        return inverted ? new(highest, lowest, -step) : new(lowest, highest, step);
    }

    /// <summary>Searches from a tick for the first that stays within the old view.</summary>
    /// <param name="from">The tick to start at.</param>
    /// <param name="step">The step towards the other end.</param>
    /// <param name="fits">Whether a tick will do.</param>
    /// <returns>The tick.</returns>
    internal static double First(double from, double step, Func<double, bool> fits)
    {
        for (var index = 0; index < Search; index++)
        {
            var tick = from + (index * step);
            if (fits(tick))
            {
                return tick;
            }
        }

        return from;
    }

    /// <summary>Works out a snap.</summary>
    /// <param name="before">The view last drawn.</param>
    /// <param name="after">The view now.</param>
    /// <param name="startLocked">Whether the start is held.</param>
    /// <param name="endLocked">Whether the end is held.</param>
    /// <param name="coarse">Widens every step.</param>
    /// <returns>The view after snapping.</returns>
    internal static Drawn<double, double> Model(
        Drawn<double, double> before,
        Drawn<double, double> after,
        bool startLocked,
        bool endLocked,
        int coarse)
    {
        var inverted = after.First > after.Second;
        if ((Near(after.First, before.First) && Near(after.Second, before.Second)) || Ticks(after, inverted, coarse) is not { } ticks)
        {
            return after;
        }

        var length = Math.Abs(before.Second - before.First);
        var same = before.First > before.Second == inverted;
        var startIn = same && Math.Abs(after.First - before.Second) < length;
        var endIn = same && Math.Abs(after.Second - before.First) < length;
        var snapped = Snapped(before, after, ticks, startIn, endIn);
        if (snapped.Equals(before))
        {
            return Held(after, before, before, false, false);
        }

        var view = Held(after, before, snapped, startLocked, endLocked);
        return Settle(view, before, after, coarse, new(startIn, endIn, startLocked, endLocked));
    }

    /// <summary>Moves a snapped view until its free ends are ticks of its own, or gives back the view asked for.</summary>
    /// <param name="view">The snapped view.</param>
    /// <param name="before">The view last drawn.</param>
    /// <param name="after">The view asked for.</param>
    /// <param name="coarse">Widens every step.</param>
    /// <param name="ends">What is known of the ends.</param>
    /// <returns>The view.</returns>
    internal static Drawn<double, double> Settle(Drawn<double, double> view, Drawn<double, double> before, Drawn<double, double> after, int coarse, SnapEnds ends)
    {
        var inverted = after.First > after.Second;
        for (var attempt = 0; attempt < Corrections + Widenings; attempt++)
        {
            if (Ticks(view, inverted, coarse) is not { } next)
            {
                break;
            }

            if (Settled(view, next, ends))
            {
                return view;
            }

            var moved = attempt < Corrections ? Realigned(view, next, ends.StartIn, ends.EndIn) : Widened(view, next);
            view = Held(view, before, moved, ends.StartLocked, ends.EndLocked);
        }

        // With no ticks to settle on, the view asked for is kept.
        return Held(view, before, after, ends.StartLocked, ends.EndLocked);
    }

    /// <summary>Gets whether every end that may move is on a tick.</summary>
    /// <param name="view">The view.</param>
    /// <param name="ticks">The ticks of the view.</param>
    /// <param name="ends">What is known of the ends.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    internal static bool Settled(Drawn<double, double> view, Drawn<double, double, double> ticks, SnapEnds ends) =>
        (ends.StartLocked || OnTick(view.First, ticks)) && (ends.EndLocked || OnTick(view.Second, ticks));

    /// <summary>Gets whether a coordinate is a whole number of steps from the first tick.</summary>
    /// <param name="value">The coordinate.</param>
    /// <param name="ticks">The ticks.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool OnTick(double value, Drawn<double, double, double> ticks) =>
        Near(value, ticks.First + (Math.Round((value - ticks.First) / ticks.Third) * ticks.Third));

    /// <summary>Moves both ends outward to whole steps.</summary>
    /// <param name="view">The view.</param>
    /// <param name="ticks">The ticks of the view.</param>
    /// <returns>A view no smaller, ending on ticks.</returns>
    internal static Drawn<double, double> Widened(Drawn<double, double> view, Drawn<double, double, double> ticks) =>
        new(
            ticks.First + (Math.Floor((view.First - ticks.First) / ticks.Third) * ticks.Third),
            ticks.First + (Math.Ceiling((view.Second - ticks.First) / ticks.Third) * ticks.Third));

    /// <summary>Moves the ends onto ticks that have changed: inside them at an end zoomed in, else outside.</summary>
    /// <param name="snapped">The view snapped so far.</param>
    /// <param name="ticks">The new ticks.</param>
    /// <param name="startIn">Whether the start moved in.</param>
    /// <param name="endIn">Whether the end moved in.</param>
    /// <returns>The view.</returns>
    internal static Drawn<double, double> Realigned(
        Drawn<double, double> snapped,
        Drawn<double, double, double> ticks,
        bool startIn,
        bool endIn) =>
        new(
            startIn || Near(snapped.First, ticks.First) ? ticks.First : ticks.First - ticks.Third,
            endIn || Near(snapped.Second, ticks.Second) ? ticks.Second : ticks.Second + ticks.Third);

    /// <summary>Ends a view on ticks outside it, or inside the old view at an end that was zoomed in.</summary>
    /// <param name="before">The view last drawn.</param>
    /// <param name="after">The view now.</param>
    /// <param name="ticks">The ticks of the view now.</param>
    /// <param name="startIn">Whether the start moved in.</param>
    /// <param name="endIn">Whether the end moved in.</param>
    /// <returns>The view.</returns>
    internal static Drawn<double, double> Snapped(
        Drawn<double, double> before,
        Drawn<double, double> after,
        Drawn<double, double, double> ticks,
        bool startIn,
        bool endIn)
    {
        var panned = startIn != endIn && !Near(after.First, before.First) && !Near(after.Second, before.Second);
        var held = Math.Abs(ticks.Third) * HalfStep;
        if (panned && Math.Abs(after.First - before.First) < held && Math.Abs(after.Second - before.Second) < held)
        {
            return before;
        }

        var length = Math.Abs(before.Second - before.First);
        var direction = Math.Sign(ticks.Third);
        return new(
            First(ticks.First - ticks.Third, ticks.Third, tick => !startIn || (before.Second - tick) * direction < length),
            First(ticks.Second + ticks.Third, -ticks.Third, tick => !endIn || (tick - before.First) * direction < length));
    }

    /// <summary>Gets the view set: the snapped one with held ends put back, unless that leaves no length.</summary>
    /// <param name="current">The view so far.</param>
    /// <param name="before">The view last drawn.</param>
    /// <param name="snapped">The snapped view.</param>
    /// <param name="startLocked">Whether the start is held.</param>
    /// <param name="endLocked">Whether the end is held.</param>
    /// <returns>The view.</returns>
    internal static Drawn<double, double> Held(
        Drawn<double, double> current,
        Drawn<double, double> before,
        Drawn<double, double> snapped,
        bool startLocked,
        bool endLocked)
    {
        var view = Drawn.Of(startLocked ? before.First : snapped.First, endLocked ? before.Second : snapped.Second);
        return Near(view.First, view.Second) ? current : view;
    }

    /// <summary>Gets whether two numbers are the same but for rounding.</summary>
    /// <param name="first">One number.</param>
    /// <param name="second">The other.</param>
    /// <returns><see langword="true"/> when close.</returns>
    internal static bool Near(double first, double second) => Math.Abs(first - second) <= Close * Math.Max(1, Math.Abs(second));

    /// <summary>What a snap knows of the ends of a view.</summary>
    /// <param name="StartIn">Whether the start moved in.</param>
    /// <param name="EndIn">Whether the end moved in.</param>
    /// <param name="StartLocked">Whether the start is held.</param>
    /// <param name="EndLocked">Whether the end is held.</param>
    internal readonly record struct SnapEnds(bool StartIn, bool EndIn, bool StartLocked, bool EndLocked);

    /// <summary>Marks each multiple of a step in view, out of order, with smaller marks between.</summary>
    /// <param name="coarse">Widens every step.</param>
    internal sealed class SteppedTicks(int coarse) : ITickGenerator
    {
        /// <summary>Gets the ticks made.</summary>
        public Tick[] Ticks { get; private set; } = [];

        /// <summary>Gets or sets the most ticks, which this does not use.</summary>
        public int MaxTickCount { get; set; }

        /// <summary>Makes the ticks.</summary>
        /// <param name="range">The view.</param>
        /// <param name="edge">The side.</param>
        /// <param name="size">The length of the axis.</param>
        /// <param name="paint">The paint.</param>
        /// <param name="labelStyle">The label style.</param>
        public void Regenerate(CoordinateRange range, Edge edge, PixelLength size, Paint paint, LabelStyle labelStyle)
        {
            var step = Step(range.Length, coarse);
            List<Tick> ticks = [];
            for (var tick = Math.Floor(range.Max / step) * step; tick >= range.Min; tick -= step)
            {
                ticks.Add(Tick.Minor(tick - (step * HalfStep)));
                ticks.Add(Tick.Major(tick, string.Empty));
            }

            Ticks = [.. ticks];
        }
    }
}
