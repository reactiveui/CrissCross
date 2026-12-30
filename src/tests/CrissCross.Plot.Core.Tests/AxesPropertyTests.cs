// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.Panels;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AxisManagerCases;
using static CrissCross.Plot.Core.Tests.AxisPanelCases;
using static CrissCross.Plot.Core.Tests.ForwardedCases;
using static CrissCross.Plot.Core.Tests.LimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Axes</c>.</summary>
public sealed class AxesPropertyTests
{
    /// <summary>Checks a panel is listed while it is added, and the bottom axis can be swapped for dates and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Panels_AndBottomAxes_AreSwapped()
    {
        var checks = PropertyCheck.Holds(Gen.Bool, static dates =>
        {
            using var plot = new Plot();
            var panel = new LegendPanel(plot.Legend);
            plot.Axes.AddPanel(panel);
            var added = Array.IndexOf(plot.Axes.GetPanels(), panel) >= 0;
            plot.Axes.Remove(panel);
            var removed = Array.IndexOf(plot.Axes.GetPanels(), panel) < 0;

            var timed = plot.Axes.DateTimeTicksBottom();
            var swapped = plot.Axes.Bottom == timed && AxisManagerCases.Count(plot.Axes.GetAxes(Edge.Bottom)) == 1;
            if (dates)
            {
                return added && removed && swapped;
            }

            var numbers = plot.Axes.NumericTicksBottom();
            return added && removed && swapped && plot.Axes.Bottom == numbers && AxisManagerCases.Count(plot.Axes.GetAxes(Edge.Bottom)) == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks linked plots follow each other until they are unlinked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LinkedAxes_FollowUntilUnlinked()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Limits, Limits, Gen.Int[0, 1 + 1], Drawn.Of), static input =>
        {
            var ((left, width, bottom, height), (a, w, b, h), how) = input;
            using var source = new Plot();
            using var target = new Plot();
            source.Axes.Link(target);
            source.Axes.SetLimits(left, left + width, bottom, bottom + height);
            source.Axes.ApplyLinkedAxisRules();
            var followed = target.Axes.GetLimits().Equals(source.Axes.GetLimits());

            if (how == 0)
            {
                source.Axes.Unlink(target);
            }
            else if (how == 1)
            {
                source.Axes.Unlink(source.Axes.Bottom);
                source.Axes.Unlink(source.Axes.Left);
            }
            else
            {
                source.Axes.UnlinkAll();
            }

            target.Axes.SetLimits(a, a + w, b, b + h);
            source.Axes.ApplyLinkedAxisRules();
            AxisLimits own = new(a, a + w, b, b + h);
            return followed && target.Axes.GetLimits().Equals(own);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () =>
        {
            using var source = new Plot();
            using var target = new Plot();
            source.Axes.Link(target.Axes.Bottom, source.Axes.Bottom, target);
        }).Throws<InvalidOperationException>();
    }

    /// <summary>Checks every kind of axis maps between pixels and coordinates, takes the room it measures and draws itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Axes_MapMeasureAndDraw()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, AxisPanelCases.Kinds - 1], Gen.Int[0, AxisPanelCases.Largest], Gen.Int[1, AxisPanelCases.Largest], Drawn.Of), static input =>
        {
            var (kind, low, span) = input;
            using var plot = new Plot();
            var axis = AxisPanelCases.Make(kind);
            axis.Min = low;
            axis.Max = low + span;
            if (kind >= AxisPanelCases.Kinds - AxisPanelCases.Two)
            {
                return Mirrors(plot, kind, axis, low, span);
            }

            PixelRect area = new(AxisPanelCases.Wide, AxisPanelCases.Size - AxisPanelCases.Wide, AxisPanelCases.Size - AxisPanelCases.Wide, AxisPanelCases.Wide);
            var pixel = axis is IXAxis across ? across.GetPixel(low, area) : ((IYAxis)axis).GetPixel(low, area);
            var back = axis is IXAxis x ? x.GetCoordinate(pixel, area) : ((IYAxis)axis).GetCoordinate(pixel, area);
            return AxisPanelCases.Near(back, low) && Distances(axis, area, span) && AxisPanelCases.Draws(plot, axis, area);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks what every axis shares: its label and tick styles, its color, the ticks given to it and its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Axes_KeepTheirStylesAndTicks()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[0, AxisPanelCases.Kinds - 1],
            Gen.UInt,
            Gen.Int[1, AxisPanelCases.Largest],
            Gen.String[Gen.Char.AlphaNumeric, 1, AxisPanelCases.Kinds],
            Drawn.Of),
            static input =>
        {
            var (kind, argb, position, text) = input;
            var axis = AxisPanelCases.Make(kind);
            var color = Color.FromARGB(argb);
            axis.Color(color);
            axis.SetTicks([position], [text]);
            using var paint = Paint.NewDisposablePaint();
            axis.TickGenerator.Regenerate(new(0, position + position), axis.Edge, new(AxisPanelCases.Size), paint, axis.TickLabelStyle);
            LabelStyle label = new() { Text = text };
            axis.LabelStyle = label;
            return axis.LabelStyle == label
                && axis.FrameLineStyle.Color == color && axis.TickLabelStyle.ForeColor == color
                && (axis is DateTimeXAxis ? axis.TickGenerator is DateTimeManual : axis.TickGenerator is NumericManual)
                && axis.TickGenerator.Ticks.Length == 1 && axis.TickGenerator.Ticks[0].Label == text
                && $"{axis}".Contains(axis.GetType().Name, StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a derived axis places positions as the standard axis of its edge does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DerivedAxes_PlaceAsTheStandardAxes()
    {
        var checks = PropertyCheck.Holds(ForwardedCases.SampleValues, static values =>
        {
            PixelRect area = new(0, ForwardedCases.Largest, ForwardedCases.Largest, 0);
            PlainHorizontal across = new() { Min = 0, Max = values.Number };
            BottomAxis bottom = new() { Min = 0, Max = values.Number };
            PlainVertical up = new() { Min = 0, Max = values.Number };
            LeftAxis left = new() { Min = 0, Max = values.Number };

            return SamePlaces(across, bottom, area, values)
                && SamePlaces(up, left, area, values)
                && SetsTicks(across, values)
                && SetsTicks(up, values);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the data limits of a pair of axes are those of the plottables on both.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataLimits_CountOnlyTheirOwnAxes()
    {
        var checks = PropertyCheck.Holds(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, Drawn.Of), static input =>
        {
            var (across, up) = input;
            using var plot = new Plot();
            var here = plot.Add.Marker(across.First, up.First);
            var there = plot.Add.Marker(across.Second, up.Second);
            there.Axes.YAxis = plot.Axes.Right;
            plot.Add.Marker(LimitCases.Far + LimitCases.Far, LimitCases.Far + LimitCases.Far).Axes.XAxis = plot.Axes.Top;
            var left = plot.Axes.GetDataLimits();
            var right = plot.Axes.GetDataLimits(plot.Axes.Bottom, plot.Axes.Right);
            return here.IsVisible && Are(left, across.First, across.First, up.First, up.First) && Are(right, across.Second, across.Second, up.Second, up.Second);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks small branches of marks, labels, date axes and legends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MarksAndAxes_HandleTheirRarerCalls()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedBranchContractCases.Most], static size =>
        {
            using var plot = new Plot();
            var marker = plot.Add.Marker(size, size);
            var position = OlderCalls.Position(marker);
            var coordinates = OlderCalls.CoordinatesOf(marker);
            plot.Axes.Link(plot);

            var polar = plot.Add.PolarAxis(size);
            polar.SetSpokes(SharedBranchContractCases.Spokes, size);
            double[] radii = [size, size];
            var points = polar.GetCoordinates(radii);

            // An arc that misses the chart keeps its whole circle.
            Coordinates far = new(SharedBranchContractCases.Side * SharedBranchContractCases.Side, SharedBranchContractCases.Side * SharedBranchContractCases.Side);
            SmithChartAxis.ImaginaryTick tick = new(size, far);
            var limits = tick.Limits;

            var mismatch = false;
            double[] ticks = [0, size];
            string[] labels = ["one"];
            try
            {
                plot.Axes.Bottom.SetTicks(ticks, labels);
            }
            catch (ArgumentException)
            {
                mismatch = true;
            }

            var odd = false;
            try
            {
                _ = ((FontWeight)int.MaxValue).ToSKFontStyleWeight();
            }
            catch (ArgumentOutOfRangeException)
            {
                odd = true;
            }

            return position.Equals(marker.Location) && coordinates.Equals(marker.Location) && points.Length == radii.Length
                && limits.HasArea && mismatch && odd;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each shorthand for a label or fill reads back what it names.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shorthands_ReadAndSetWhatTheyName()
    {
        var checks = PropertyCheck.Holds(Gen.Char['a', 'z'].Array[1, 8], static letters =>
        {
            var text = new string(letters);
            using var plot = new Plot();
            LabelStyle style = new() { Text = text };
            var note = plot.Add.Annotation(text);
            note.LabelStyle = style;
            var callout = plot.Add.Callout(text, 0, 0, 1, 1);
            callout.LabelStyle = style;
            var area = plot.Add.FillY([0D, 1D], [1D, 1D], [0D, 0D]);
            var axes = new Axes { XAxis = plot.Axes.Top, YAxis = plot.Axes.Right };
            area.Axes = axes;
            return ReferenceEquals(note.LabelStyle, style)
                && ReferenceEquals(callout.LabelStyle, style)
                && ReferenceEquals(area.Axes, axes);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a pair of axes turns positions into pixels and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisPairs_ConvertBothWays()
    {
        var checks = PropertyCheck.HoldsForSlowRule(ValueCases.Numbers, static input =>
        {
            var (a, b, c, d) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(0, ValueCases.Side, 0, ValueCases.Side);
            plot.RenderInMemory(ValueCases.Side * ValueCases.Half, ValueCases.Side * ValueCases.Half);
            Axes pair = new() { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = plot.RenderManager.LastRender.DataRect };
            CoordinateLine segment = new(a, b, c, d);
            CoordinateRect area = new(0, a, 0, b);
            var ok = Axes.Default.XAxis is null && Axes.Default.YAxis is null;

            // The same conversions are reachable through the interface, so both are checked against each other.
            foreach (var axes in new IAxes[] { pair })
            {
                Pixel pixel = new(axes.GetPixelX(a), axes.GetPixelY(b));
                var back = axes.GetCoordinates(pixel);
                var line = axes.GetPixelLine(segment);
                var rect = axes.GetPixelRect(area);
                ok &= ValueCases.Near(back.X, a) && ValueCases.Near(back.Y, b) && ValueCases.Near(axes.GetCoordinateX(pixel.X), a) && ValueCases.Near(axes.GetCoordinateY(pixel.Y), b)
                    && ValueCases.Near(line.X1, pixel.X) && ValueCases.Near(line.Y1, pixel.Y) && ValueCases.Near(line.X2, pair.GetPixelX(c)) && ValueCases.Near(line.Y2, pair.GetPixelY(d))
                    && ValueCases.Near(rect.Right, pixel.X) && ValueCases.Near(rect.Top, pixel.Y) && rect.Equals(pair.GetPixelRect(area))
                    && pair.GetPixelLine(segment).Equals(line) && pair.GetCoordinates(pixel).Equals(back)
                    && ValueCases.Near(pair.GetCoordinateX(pixel.X), a) && ValueCases.Near(pair.GetCoordinateY(pixel.Y), b);
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
