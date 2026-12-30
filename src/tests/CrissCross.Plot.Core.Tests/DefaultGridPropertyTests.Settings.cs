// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Grids;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.AxisPanelCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using DefaultGrid = CrissCross.Plot.Grids.DefaultGrid;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>DefaultGrid</c>.</summary>
public sealed class DefaultGridPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<DefaultGrid>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a grid's line settings are its own, and it draws across the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grid_DrawsTheLinesAskedFor()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.UInt, Gen.UInt, Gen.Int[1, AxisPanelCases.Kinds], Gen.Bool, Drawn.Of), static input =>
        {
            var (major, minor, width, beneath) = input;
            using var plot = new Plot();
            var grid = new DefaultGrid(plot.Axes.Bottom, plot.Axes.Left) { IsBeneathPlottables = beneath };
            grid.LineColor = Color.FromARGB(major);
            var named = grid.MajorLineColor == Color.FromARGB(major);
            grid.MajorLineColor = Color.FromARGB(minor);
            grid.MinorLineColor = Color.FromARGB(major);
            grid.LineWidth = width;
            grid.MajorLineWidth = grid.LineWidth + 1;
            grid.MinorLineWidth = width;
            grid.LinePattern = LinePattern.Dotted;
            var patterned = grid.MajorLinePattern == LinePattern.Dotted;
            grid.MajorLinePattern = LinePattern.Dashed;
            var kept = named && patterned && grid.LineColor == Color.FromARGB(minor) && grid.MinorLineColor == Color.FromARGB(major)
                && grid.XAxisStyle.MajorLineStyle.Color == Color.FromARGB(minor) && grid.YAxisStyle.MinorLineStyle.Color == Color.FromARGB(major)
                && AxisPanelCases.Near(grid.LineWidth, width + 1) && AxisPanelCases.Near(grid.MinorLineWidth, width) && grid.LinePattern == LinePattern.Dashed
                && grid.IsBeneathPlottables == beneath && grid.IsVisible && grid.XAxis == plot.Axes.Bottom && grid.YAxis == plot.Axes.Left;
            grid.MajorLineColor = Colors.Red;
            grid.XAxis = plot.Axes.Top;
            grid.YAxis = plot.Axes.Right;
            grid.XAxis = plot.Axes.Bottom;
            grid.YAxis = plot.Axes.Left;
            plot.Axes.SetLimits(0, AxisPanelCases.Largest, 0, AxisPanelCases.Largest);
            _ = plot.GetImage(AxisPanelCases.Size, AxisPanelCases.Size);
            using SKBitmap bitmap = new(AxisPanelCases.Size, AxisPanelCases.Size);
            using SKCanvas canvas = new(bitmap);
            PixelRect figure = new(0, AxisPanelCases.Size, AxisPanelCases.Size, 0);
            using var pack = new RenderPack(plot, figure, canvas);
            pack.CalculateLayout();
            using var paint = Paint.NewDisposablePaint();
            plot.Axes.Bottom.RegenerateTicks(new(pack.DataRect.Width), paint);
            plot.Axes.Left.RegenerateTicks(new(pack.DataRect.Height), paint);
            grid.Render(pack);
            return kept && Painted(bitmap);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>DefaultGrid</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(DefaultGrid o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "DefaultGrid.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "DefaultGrid.IsBeneathPlottables", values.Flag, x => o.IsBeneathPlottables = x, () => o.IsBeneathPlottables);
        Expect(problems, "DefaultGrid.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Expect(problems, "DefaultGrid.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Expect(problems, "DefaultGrid.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Expect(problems, "DefaultGrid.MajorLineColor", Tint(values), x => o.MajorLineColor = x, () => o.MajorLineColor);
        Expect(problems, "DefaultGrid.MinorLineColor", Tint(values), x => o.MinorLineColor = x, () => o.MinorLineColor);
        Expect(problems, "DefaultGrid.MajorLineWidth", AsSingle(values), x => o.MajorLineWidth = x, () => o.MajorLineWidth);
        Expect(problems, "DefaultGrid.MinorLineWidth", AsSingle(values), x => o.MinorLineWidth = x, () => o.MinorLineWidth);
        Expect(problems, "DefaultGrid.MajorLinePattern", Pattern(values), x => o.MajorLinePattern = x, () => o.MajorLinePattern);
    }
}
