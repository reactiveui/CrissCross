// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using Crosshair = CrissCross.Plot.Plottables.Crosshair;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Crosshair"/>.</summary>
public sealed partial class CrosshairPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Crosshair(),
                SettingCheck.Of<Crosshair, float>(
                    nameof(Crosshair.MarkerSize),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerSize = value,
                    static owner => owner.MarkerSize),
                SettingCheck.Of<Crosshair, Color>(
                    nameof(Crosshair.MarkerFillColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerFillColor = value,
                    static owner => owner.MarkerFillColor),
                SettingCheck.Of<Crosshair, Color>(
                    nameof(Crosshair.MarkerLineColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerLineColor = value,
                    static owner => owner.MarkerLineColor),
                SettingCheck.Of<Crosshair, float>(
                    nameof(Crosshair.MarkerLineWidth),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerLineWidth = value,
                    static owner => owner.MarkerLineWidth)) > 0).IsTrue();

    /// <summary>Checks a crosshair writes each label shortcut to both of its lines.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Crosshair_ShortcutsReachBothLines()
    {
        var checks = PropertyCheck.Holds(PlottableAliasCases.SampleValues, static v =>
        {
            var crosshair = new Crosshair { TextColor = v.Colors.First, TextBackgroundColor = v.Colors.Second, FontBold = v.Flags.First, FontName = v.Texts.First };
            LabelStyle[] styles = [crosshair.HorizontalLine.LabelStyle, crosshair.VerticalLine.LabelStyle];
            return crosshair.TextColor == v.Colors.First
                && crosshair.TextBackgroundColor == v.Colors.Second
                && crosshair.FontBold == v.Flags.First
                && crosshair.FontName == v.Texts.First
                && Array.TrueForAll(styles, style =>
                    style.ForeColor == v.Colors.First && style.BackgroundColor == v.Colors.Second && style.Bold == v.Flags.First && style.FontName == v.Texts.First);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a crosshair keeps the pattern of its lines, reports its place and hides completely.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Crosshair_ReportsItsPlace()
    {
        var number = Gen.Int[-PlottableOptionCases.Maximum, PlottableOptionCases.Maximum];

        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(number, number, Drawn.Of), static input =>
        {
            var (x, y) = input;
            using var plot = new Plot();
            var cross = plot.Add.Crosshair(x, y);
            cross.LinePattern = LinePattern.Dashed;
            var ignored = cross.GetAxisLimits();
            cross.EnableAutoscale = true;
            var limits = cross.GetAxisLimits();
            cross.IsVisible = false;
            _ = plot.GetImage(PlottableOptionCases.Size, PlottableOptionCases.Size);
            AxisLimits expected = new(x, x, y, y);
            return cross.LinePattern == LinePattern.Dashed && cross.VerticalLine.LinePattern == LinePattern.Dashed
                && limits.Equals(expected) && ignored.Equals(AxisLimits.NoLimits);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks drawings of empty or out-of-view data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task OutOfViewData_DrawsNothing()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[SharedTailContractCases.Most, SharedTailContractCases.Side], static size =>
        {
            using var plot = new Plot();
            var values = new double[size];
            values[1] = size;
            var signal = plot.Add.Signal(values);
            plot.Axes.SetLimits(SharedTailContractCases.Far, SharedTailContractCases.Far + SharedTailContractCases.Far, 0, size);
            plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);
            plot.Axes.SetLimits(size, 0, 0, size);
            signal.MinRenderIndex = SharedTailContractCases.Most / SharedTailContractCases.Half;
            signal.MaxRenderIndex = 1;
            plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);

            Coordinates3d[][] one = [[new(0, 0, size)]];
            Coordinates3d[][] nothing = [];
            var contours = plot.Add.ContourLines(new RectangularGrid<Coordinates3d>(one));
            var refused = false;
            try
            {
                contours.Update(new RectangularGrid<Coordinates3d>(nothing));
            }
            catch (InvalidOperationException)
            {
                refused = true;
            }

            using var surface = Drawing.CreateSurface(SharedTailContractCases.Side, SharedTailContractCases.Side);
            using RenderPack pack = new(plot, new(0, SharedTailContractCases.Side, SharedTailContractCases.Side, 0), surface.Canvas);
            contours.IsVisible = false;
            contours.Render(pack);
            contours.IsVisible = true;
            contours.Render(pack);
            var cross = plot.Add.Crosshair(size, size);
            cross.IsVisible = false;
            cross.RenderLast(pack);
            return refused;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
