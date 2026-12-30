// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.AxisPanels.Experimental;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using LegendPanel = CrissCross.Plot.Panels.LegendPanel;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>LegendPanel</c>.</summary>
public sealed class LegendPanelPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LegendPanel>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks every panel measures a size, takes a place beside the data and draws there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Panels_TakeTheirPlace()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, HostCases.Most], Gen.Int[0, HostCases.Most], Drawn.Of), static input =>
        {
            var (size, offset) = input;
            using var plot = new Plot();
            var heatmap = plot.Add.Heatmap(new RectangularGrid<double>([[0, 1], [1, 0]]));
            plot.Add.Marker(0, 0).LegendText = "entry";
            plot.Title("title");
            plot.RenderInMemory(HostCases.Side, HostCases.Side);
            using SKBitmap bitmap = new(HostCases.Side, HostCases.Side);
            using SKCanvas canvas = new(bitmap);
            using RenderPack pack = new(plot, new(0, HostCases.Side, HostCases.Side, 0), canvas);
            pack.CalculateLayout();
            PixelRect data = new(HostCases.Most, HostCases.Side - HostCases.Most, HostCases.Side - HostCases.Most, HostCases.Most);
            IPanel[] panels =
            [
                new BottomAxis(), new TopAxis(), new LeftAxis(), new RightAxis(), new DateTimeXAxis(), new LeftAxisWithSubtitle(),
                new MirroredXAxis(plot.Axes.Bottom, Edge.Top), new MirroredYAxis(plot.Axes.Left, Edge.Right),
                new Panels.TitlePanel(), new Panels.ColorBar(heatmap), new Panels.LegendPanel(plot.Legend),
            ];
            var ok = true;
            foreach (var panel in panels)
            {
                using var paint = Paint.NewDisposablePaint();
                panel.MinimumSize = size;
                panel.MaximumSize = size + HostCases.Most;
                panel.ShowDebugInformation = false;
                var measured = panel.Measure(paint);
                var place = panel.GetPanelRect(data, size, offset, paint);
                panel.Render(pack, size, offset);
                panel.IsVisible = false;
                var outside = panel.Edge switch
                {
                    Edge.Left => place.Right <= data.Left + HostCases.Tolerance,
                    Edge.Right => place.Left >= data.Right - HostCases.Tolerance,
                    Edge.Top => place.Bottom <= data.Top + HostCases.Tolerance,
                    _ => place.Top >= data.Bottom - HostCases.Tolerance,
                };
                ok &= measured >= 0 && !panel.IsVisible && !panel.ShowDebugInformation && panel.MaximumSize >= panel.MinimumSize && outside;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>LegendPanel</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(LegendPanel o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LegendPanel.Alignment", Member<Alignment>(values), x => o.Alignment = x, () => o.Alignment);
        Expect(problems, "LegendPanel.Padding", Padding(values), x => o.Padding = x, () => o.Padding);
        Expect(problems, "LegendPanel.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "LegendPanel.Edge", Member<Edge>(values), x => o.Edge = x, () => o.Edge);
        Expect(problems, "LegendPanel.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "LegendPanel.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "LegendPanel.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
    }
}
