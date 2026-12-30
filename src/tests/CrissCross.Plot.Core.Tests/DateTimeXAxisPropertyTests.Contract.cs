// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.AxisPanels.Experimental;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.SharedTailContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DateTimeXAxis</c>.</summary>
public sealed partial class DateTimeXAxisPropertyTests
{
    /// <summary>Checks <c>DateTimeXAxis</c> converts positions to pixels and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPixelAndGetCoordinate_AreInverses()
    {
        var checks = PropertyCheck.Holds(AxisContractChecks.Placements, static placement =>
        {
            var axis = new DateTimeXAxis();
            return axis.Edge == Edge.Bottom && AxisContractChecks.Converts(axis, range => axis.Range = range, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the panel of <c>DateTimeXAxis</c> sits outside the data area on its own side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPanelRect_SitsOutsideTheData()
    {
        var checks = PropertyCheck.Holds(AxisContractChecks.Placements, static placement =>
        {
            var axis = new DateTimeXAxis();
            return AxisContractChecks.SitsOutside(axis, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks <c>DateTimeXAxis</c> takes room and draws only while shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task MeasureAndRender_FollowVisibility()
    {
        var checks = PropertyCheck.HoldsForSlowRule(AxisContractChecks.Placements, static placement =>
        {
            var axis = new DateTimeXAxis();
            axis.FrameLineStyle.IsVisible = true;
            return AxisContractChecks.DrawsOnlyWhenShown(axis, range => axis.Range = range, placement);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the title of <c>DateTimeXAxis</c> takes the padding given and says where it was drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelPadding_ReachesTheDrawnTitle()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, 30], static value =>
        {
            var axis = new DateTimeXAxis();
            return AxisContractChecks.PadsItsTitle(axis, x => axis.LabelPadding = x, () => new(axis.LabelPadding, axis.LabelLastRenderPixelRect), value);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every axis converts positions to pixels and back, keeps its styles and takes its own ticks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Axes_ConvertAndKeepStyles()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, HostCases.Most], Gen.Int[1, HostCases.Most], Drawn.Of), static input =>
        {
            var (position, span) = input;
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            PixelRect area = new(0, HostCases.Side, HostCases.Side, 0);
            IXAxis[] across = [new BottomAxis(), new TopAxis(), new DateTimeXAxis(), new MirroredXAxis(plot.Axes.Bottom, Edge.Top)];
            IYAxis[] up = [new LeftAxis(), new RightAxis(), new LeftAxisWithSubtitle(), new MirroredYAxis(plot.Axes.Left, Edge.Right)];
            plot.Axes.SetLimits(0, span, 0, span);
            var ok = true;
            for (var index = 0; index < across.Length; index++)
            {
                IAxis[] pair = [across[index], up[index]];
                foreach (var axis in pair)
                {
                    if (axis is not (MirroredXAxis or MirroredYAxis))
                    {
                        axis.Min = 0;
                        axis.Max = span;
                    }

                    TickMarkStyle major = new();
                    TickMarkStyle minor = new();
                    axis.MajorTickStyle = major;
                    axis.MinorTickStyle = minor;
                    var pixel = axis.GetPixel(position, area);
                    var length = axis.GetPixelDistance(span, area);
                    ok &= ReferenceEquals(axis.MajorTickStyle, major) && ReferenceEquals(axis.MinorTickStyle, minor) && axis.FrameLineStyle is not null
                        && Math.Abs(axis.GetCoordinate(pixel, area) - position) < HostCases.Tolerance && Math.Abs(length - HostCases.Side) < HostCases.Tolerance
                        && Math.Abs(axis.GetCoordinateDistance((float)length, area) - span) < HostCases.Tolerance
                        && axis.TickGenerator is not null && axis.Edge.IsVertical() == axis is IYAxis;
                    if (axis is DateTimeXAxis)
                    {
                        continue;
                    }

                    axis.SetTicks([position], ["mark"]);
                    ok &= axis.TickGenerator!.Ticks.Length <= 1;
                }

                ok &= Math.Abs(across[index].Width - span) < HostCases.Tolerance && Math.Abs(up[index].Height - span) < HostCases.Tolerance;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks linked views, fresh ranges, bad edges and replaced date axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RarePaths_Answer()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedTailContractCases.Most], static size =>
        {
            using var plot = new Plot();
            using var other = new Plot();
            plot.Axes.Link(other, x: true, y: false);
            plot.Axes.SetLimitsX(0, size);
            other.Axes.SetLimitsX(0, size + size);
            plot.Axes.ApplyLinkedAxisRules();
            other.Axes.SetLimitsX(plot.Axes.Bottom.Min, plot.Axes.Bottom.Max);
            plot.Axes.ApplyLinkedAxisRules();

            using var fresh = new Plot();
            _ = fresh.Add.Marker(size, size);
            fresh.Axes.AutoScaleExpand();
            using var surface = Drawing.CreateSurface(SharedTailContractCases.Side, SharedTailContractCases.Side);
            var badEdge = false;
            try
            {
                AxisBase.DrawFrame(new(plot, new(0, SharedTailContractCases.Side, SharedTailContractCases.Side, 0), surface.Canvas), new(0, size, size, 0), (Edge)int.MaxValue, new());
            }
            catch (ArgumentOutOfRangeException)
            {
                badEdge = true;
            }

            var notADateAxis = false;
            try
            {
                _ = new NumericDateAxis().ConvertToCoordinateSpace([new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified)]);
            }
            catch (InvalidOperationException)
            {
                notADateAxis = true;
            }

            var outside = RefusedIndexes(size);
            var odd = false;
            try
            {
                _ = ((FontWeight)(-1)).ToSKFontStyleWeight();
            }
            catch (ArgumentOutOfRangeException)
            {
                odd = true;
            }

            return badEdge && notADateAxis && outside == SharedTailContractCases.Half && odd;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
