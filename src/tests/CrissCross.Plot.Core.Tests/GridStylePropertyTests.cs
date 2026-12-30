// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Grids;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="GridStyle"/>.</summary>
public sealed partial class GridStylePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new GridStyle(),
                SettingCheck.Of<GridStyle, LineStyle>(
                    nameof(GridStyle.MajorLineStyle),
                    Gen.Const(static () => new LineStyle()),
                    static (owner, value) => owner.MajorLineStyle = value,
                    static owner => owner.MajorLineStyle),
                SettingCheck.Of<GridStyle, LineStyle>(
                    nameof(GridStyle.MinorLineStyle),
                    Gen.Const(static () => new LineStyle()),
                    static (owner, value) => owner.MinorLineStyle = value,
                    static owner => owner.MinorLineStyle),
                SettingCheck.Of<GridStyle, int>(
                    nameof(GridStyle.MaximumNumberOfGridLines),
                    ValidValues.Whole,
                    static (owner, value) => owner.MaximumNumberOfGridLines = value,
                    static owner => owner.MaximumNumberOfGridLines),
                SettingCheck.Of<GridStyle, Color>(
                    nameof(GridStyle.FillColor1),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.FillColor1 = value,
                    static owner => owner.FillColor1),
                SettingCheck.Of<GridStyle, Color>(
                    nameof(GridStyle.FillColor2),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.FillColor2 = value,
                    static owner => owner.FillColor2)) > 0).IsTrue();

    /// <summary>Checks every grid keeps its settings and draws with them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grids_KeepTheirSettings()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Bool, static beneath =>
        {
            using var plot = new Plot();
            plot.RenderInMemory(HostCases.Side, HostCases.Side);
            using SKBitmap bitmap = new(HostCases.Side, HostCases.Side);
            bitmap.Erase(SKColors.Transparent);
            var ok = true;
            foreach (var grid in new IGrid[] { new DefaultGrid(plot.Axes.Bottom, plot.Axes.Left) })
            {
                GridStyle horizontal = new();
                GridStyle vertical = new();
                grid.XAxisStyle = horizontal;
                grid.YAxisStyle = vertical;
                grid.IsBeneathPlottables = beneath;
                grid.IsVisible = beneath;
                grid.XAxis = plot.Axes.Bottom;
                grid.YAxis = plot.Axes.Left;
                using (SKCanvas canvas = new(bitmap))
                {
                    using RenderPack pack = new(plot, new(0, HostCases.Side, HostCases.Side, 0), canvas);
                    pack.CalculateLayout();
                    grid.Render(pack);
                }

                ok &= ReferenceEquals(grid.XAxisStyle, horizontal) && ReferenceEquals(grid.YAxisStyle, vertical) && grid.IsBeneathPlottables == beneath
                    && grid.IsVisible == beneath && ReferenceEquals(grid.XAxis, plot.Axes.Bottom) && ReferenceEquals(grid.YAxis, plot.Axes.Left);
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
