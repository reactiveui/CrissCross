// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using PlottablesMarkers = CrissCross.Plot.Plottables.Markers;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>PlottablesMarkers</c>.</summary>
internal static class PlottablesMarkersCases
{
    /// <summary>Sets every setting of <c>PlottablesMarkers</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PlottablesMarkers o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Markers.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "Markers.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Markers.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "Markers.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "Markers.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "Markers.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "Markers.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "Markers.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "Markers.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "Markers.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "Markers.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "Markers.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "Markers.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "Markers.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "Markers.Color", Tint(values), x => o.Color = x, () => o.Color);
    }
}
