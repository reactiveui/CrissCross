// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CrissCross.Plot.DataViews;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.PlottableSettingDrawingCases;
using DataStreamer = CrissCross.Plot.Plottables.DataStreamer;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a streamer keeps its newest values, and draws them where each view puts them.</summary>
public sealed partial class DataStreamerPropertyTests
{
    /// <summary>The largest value tried.</summary>
    private const int Maximum = 20;

    /// <summary>The most values a streamer holds in these checks.</summary>
    private const int Capacity = 8;

    /// <summary>The width of each drawing.</summary>
    private const int Width = 300;

    /// <summary>The height of each drawing.</summary>
    private const int Height = 200;

    /// <summary>The fewest values a streamer holds in these checks, which is also the fewest that make a line.</summary>
    private const int Fewest = 2;

    /// <summary>How many times over a ring is filled, and how far the view reaches above and below, in largest values.</summary>
    private const int Twice = 2;

    /// <summary>The widest distance between values.</summary>
    private const int Widest = 3;

    /// <summary>The parts that the blank share is chosen from.</summary>
    private const int Shares = 8;

    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>Gets a capacity, the values streamed, and the period and offset.</summary>
    private static Gen<Input> Inputs { get; } =
        from capacity in Gen.Int[Fewest, Capacity]
        from values in Gen.Int[-Maximum, Maximum].Select(static value => (double)value).Array[0, Capacity * Twice]
        from period in Gen.Int[1, Widest]
        from offset in Gen.Int[-Maximum, Maximum]
        from blank in Gen.Int[0, Shares]
        select new Input(capacity, values, period, offset, (double)blank / Shares);

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new DataStreamer(new Plot(), [1, 1]),
                SettingCheck.Of<DataStreamer, LinePattern>(
                    nameof(DataStreamer.LinePattern),
                    Gen.OneOf(LinePattern.Solid, LinePattern.Dashed, LinePattern.DenselyDashed, LinePattern.Dotted),
                    static (owner, value) => owner.LinePattern = value,
                    static owner => owner.LinePattern),
                SettingCheck.Of<DataStreamer, float>(
                    nameof(DataStreamer.MarkerSize),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerSize = value,
                    static owner => owner.MarkerSize),
                SettingCheck.Of<DataStreamer, Color>(
                    nameof(DataStreamer.MarkerFillColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerFillColor = value,
                    static owner => owner.MarkerFillColor),
                SettingCheck.Of<DataStreamer, Color>(
                    nameof(DataStreamer.MarkerLineColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerLineColor = value,
                    static owner => owner.MarkerLineColor),
                SettingCheck.Of<DataStreamer, float>(
                    nameof(DataStreamer.MarkerLineWidth),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerLineWidth = value,
                    static owner => owner.MarkerLineWidth)) > 0).IsTrue();

    /// <summary>Checks the streamer holds the newest values in a ring, and remembers the extremes of all of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Data_KeepsTheNewestValues()
    {
        var checks = PropertyCheck.Holds(Inputs, static input =>
        {
            using var plot = new Plot();
            var streamer = plot.Add.DataStreamer(input.Capacity);
            streamer.Period = input.Period;
            streamer.Data.OffsetX = input.Offset;
            var ring = new double[input.Capacity];
            Array.Fill(ring, double.NaN);
            var low = double.PositiveInfinity;
            var high = double.NegativeInfinity;
            for (var i = 0; i < input.Values.Length; i++)
            {
                ring[i % input.Capacity] = input.Values[i];
                low = Math.Min(low, input.Values[i]);
                high = Math.Max(high, input.Values[i]);
            }

            streamer.AddRange(input.Values);
            var matches = streamer.Data.Data.AsSpan().SequenceEqual(ring) && streamer.CountTotal == input.Values.Length
                && streamer.Count == input.Capacity && streamer.HasNewData
                && streamer.Data.NextIndex == input.Values.Length % input.Capacity;
            if (input.Values.Length == 0)
            {
                return matches && streamer.GetAxisLimits() == AxisLimits.NoLimits;
            }

            var loose = streamer.Data.GetAxisLimits(tight: false);
            var right = input.Offset + (input.Capacity * input.Period);
            matches &= streamer.Data.NewestPoint.CompareTo(input.Values[^1]) == 0
                && loose == new AxisLimits(input.Offset, right, low, high)
                && streamer.GetAxisLimits().Rect.YRange == CoordinateRange.Extrema(ring);
            streamer.Clear(input.Offset);
            return matches && streamer.CountTotal == 0 && Array.TrueForAll(streamer.Data.Data, value => value.CompareTo(input.Offset) == 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a wiping view draws the new values over the old, in either direction, with a gap after the newest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wipe_DrawsNewOverOld()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Inputs, Gen.Bool, Drawn.Of), static pair =>
        {
            var (input, right) = pair;
            using var plot = new Plot();
            var streamer = CreateDrawn(plot, input);
            if (right)
            {
                streamer.ViewWipeRight(input.Blank);
            }
            else
            {
                streamer.ViewWipeLeft();
            }

            return Matches(plot, streamer, ExpectedWipe(input, streamer.Data.Data, right));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a scrolling view draws the values in order of age, against the side new values arrive on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scroll_DrawsInOrderOfAge()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Inputs, Gen.Bool, Drawn.Of), static pair =>
        {
            var (input, newOnRight) = pair;
            using var plot = new Plot();
            var streamer = CreateDrawn(plot, input);
            if (newOnRight)
            {
                streamer.ViewScrollLeft();
            }
            else
            {
                streamer.ViewScrollRight();
            }

            return Matches(plot, streamer, ExpectedScroll(input, newOnRight));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a filled streamer draws differently above and below its base line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fill_ColorsEachSideOfItsBase()
    {
        using var plot = new Plot();
        var streamer = plot.Add.DataStreamer(Capacity);
        double[] values = [1, -1, 1, -1, 1, -1, 1, -1];
        streamer.Add(values);
        var bare = plot.GetImage(Width, Height).GetImageBytes();

        streamer.FillY = true;
        streamer.FillYColor = Colors.Red;
        var red = plot.GetImage(Width, Height).GetImageBytes();
        streamer.FillYBelowColor = Colors.Green;
        var both = plot.GetImage(Width, Height).GetImageBytes();

        await Assert.That(red.AsSpan().SequenceEqual(bare)).IsFalse();
        await Assert.That(both.AsSpan().SequenceEqual(red)).IsFalse();
        await Assert.That(streamer.FillYColor).IsEqualTo(Colors.Red);
        await Assert.That(streamer.HasNewData).IsFalse();
    }

    /// <summary>Checks a custom view is the one that draws, and missing values are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomView_Draws()
    {
        using var plot = new Plot();
        var streamer = plot.Add.DataStreamer(Capacity);
        var view = new Scroll(streamer, true);

        streamer.ViewCustom(view);
        streamer.Add([1, 1]);

        await Assert.That(streamer.Renderer).IsSameReferenceAs(view);
        await Assert.That(view.Streamer).IsSameReferenceAs(streamer);
        await Assert.That(() => streamer.Add((double[])null!)).Throws<ArgumentException>();
    }

    /// <summary>Checks a streamer fills between its data and its fill value, in the color for that side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataStreamer_FillsToItsFillValueInTheColorOfThatSide()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(
            Gen.Int[-PlottableSettingDrawingCases.Span, PlottableSettingDrawingCases.Span],
            Gen.Int[-PlottableSettingDrawingCases.Span, PlottableSettingDrawingCases.Span],
            Drawn.Of).Where(static pair => Math.Abs(pair.First - pair.Second) >= PlottableSettingDrawingCases.Rounding),
            static input =>
        {
            var (level, baseline) = input;
            using var plot = Picture.Blank();
            var streamer = plot.Add.DataStreamer(Streamed);
            streamer.ManageAxisLimits = false;
            for (var index = 0; index < Streamed; index++)
            {
                streamer.Add(level);
            }

            streamer.FillY = true;
            streamer.FillYValue = baseline;
            streamer.FillYAboveColor = PlottableSettingDrawingCases.Ink;
            streamer.FillYBelowColor = PlottableSettingDrawingCases.Other;
            var picture = Picture.Of(plot);

            return picture.Shows(
                PlottableSettingDrawingCases.QuarterTurn / (PlottableSettingDrawingCases.Tenth + PlottableSettingDrawingCases.Tenth),
                (level + baseline) / (double)PlottableSettingDrawingCases.Rounding,
                level > baseline ? PlottableSettingDrawingCases.Ink : PlottableSettingDrawingCases.Other);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks streaming plottables that are empty, unmanaged or wrongly set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Streams_HandleEmptyAndWrongSettings()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedBranchContractCases.Most], static size =>
        {
            using var plot = new Plot();
            var empty = plot.Add.DataStreamer(size);
            empty.UpdateAxisLimits(plot);
            var path = plot.Add.DataStreamerXY(size + size);
            path.ManageAxisLimits = false;
            Coordinates low = new(size, 0);
            Coordinates high = new(size, size);
            path.Add(low);
            path.Add(high);
            path.UpdateAxisLimits(plot);
            var broken = plot.Add.Function(static _ => double.NaN);
            plot.Axes.SetLimits(0, size + size, 0, size + size);
            plot.RenderInMemory(SharedBranchContractCases.Side, SharedBranchContractCases.Side);

            var logger = plot.Add.DataLogger();
            logger.Add(0, 0);
            logger.Add(size, size);
            logger.ConnectStyle = (ConnectStyle)int.MaxValue;
            var refused = false;
            try
            {
                plot.RenderInMemory(SharedBranchContractCases.Side, SharedBranchContractCases.Side);
            }
            catch (NotSupportedException)
            {
                refused = true;
            }

            return refused && broken is not null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Creates a streamer on a plot that has been drawn once, so values have places on screen.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="input">The values and spacing.</param>
    /// <returns>The streamer.</returns>
    private static DataStreamer CreateDrawn(Plot plot, Input input)
    {
        var streamer = plot.Add.DataStreamer(input.Capacity);
        streamer.Period = input.Period;
        streamer.Data.OffsetX = input.Offset;
        streamer.Data.OffsetY = input.Offset;
        streamer.ManageAxisLimits = false;
        streamer.AddRange(input.Values);
        plot.Axes.SetLimits(-Maximum, Maximum * Widest, -Maximum * Twice, Maximum * Twice);
        plot.RenderInMemory(Width, Height);
        return streamer;
    }

    /// <summary>Works out the lines of a wiping view.</summary>
    /// <param name="input">The values and spacing.</param>
    /// <param name="ring">The values held.</param>
    /// <param name="right">Whether new values are drawn from the left.</param>
    /// <returns>The lines, in data coordinates.</returns>
    private static List<List<Coordinates>> ExpectedWipe(Input input, double[] ring, bool right)
    {
        var next = input.Values.Length % input.Capacity;
        var blank = right ? (int)(input.Blank * input.Capacity) : 0;
        List<Coordinates> newest = [];
        List<Coordinates> oldest = [];
        for (var i = 0; i < input.Capacity; i++)
        {
            var point = new Coordinates(((right ? i : input.Capacity - i) * input.Period) + input.Offset, ring[i] + input.Offset);
            (i < next ? newest : oldest).Add(point);
        }

        var skipped = Math.Min(blank, oldest.Count);
        oldest.RemoveRange(0, skipped);
        newest.RemoveRange(0, Math.Min(blank - skipped, newest.Count));
        if (!right)
        {
            newest.Reverse();
            oldest.Reverse();
        }

        List<List<Coordinates>> lines = right ? [oldest, newest] : [newest, oldest];
        _ = lines.RemoveAll(static line => line.Count <= 1);
        return lines;
    }

    /// <summary>Works out the line of a scrolling view.</summary>
    /// <param name="input">The values and spacing.</param>
    /// <param name="newOnRight">Whether new values arrive on the right.</param>
    /// <returns>The line, in data coordinates.</returns>
    private static List<List<Coordinates>> ExpectedScroll(Input input, bool newOnRight)
    {
        var count = Math.Min(input.Values.Length, input.Capacity);
        if (count < Fewest)
        {
            return [];
        }

        var held = input.Values[^count..];
        if (!newOnRight)
        {
            Array.Reverse(held);
        }

        var shift = newOnRight ? input.Capacity - count : 0;
        List<Coordinates> line = [];
        for (var i = 0; i < count; i++)
        {
            line.Add(new(((i + shift) * input.Period) + input.Offset, held[i] + input.Offset));
        }

        return [line];
    }

    /// <summary>Checks a view draws the expected lines.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="streamer">The streamer.</param>
    /// <param name="expected">The lines, in data coordinates.</param>
    /// <returns>Whether they match.</returns>
    private static bool Matches(Plot plot, DataStreamer streamer, List<List<Coordinates>> expected)
    {
        plot.RenderInMemory(Width, Height);
        using var surface = SKSurface.Create(new SKImageInfo(Width, Height));
        using var pack = new RenderPack(plot, new(0, Width, Height, 0), surface.Canvas);
        var segments = streamer.Renderer.GetSegments(pack);
        var matches = segments.Count == expected.Count;
        for (var line = 0; matches && line < expected.Count; line++)
        {
            matches = segments[line].Length == expected[line].Count;
            for (var i = 0; matches && i < expected[line].Count; i++)
            {
                var pixel = streamer.Axes.GetPixel(expected[line][i]);
                matches = Near(segments[line][i].X, pixel.X) && Near(segments[line][i].Y, pixel.Y);
            }
        }

        return matches;
    }

    /// <summary>Checks two pixel positions are the same. A place that holds no value yet has no position.</summary>
    /// <param name="actual">The position found.</param>
    /// <param name="expected">The position expected.</param>
    /// <returns>Whether they match.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Near(float actual, float expected) => float.IsNaN(expected) ? float.IsNaN(actual) : Math.Abs(actual - expected) < Tolerance;

    /// <summary>The values given to a streamer and how they are placed.</summary>
    /// <param name="Capacity">How many values it holds.</param>
    /// <param name="Values">The values, oldest first.</param>
    /// <param name="Period">The distance between values.</param>
    /// <param name="Offset">The shift along both axes.</param>
    /// <param name="Blank">The share of the view left blank after the newest value.</param>
    private sealed record Input(int Capacity, double[] Values, double Period, double Offset, double Blank);
}
