// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Marker = CrissCross.Plot.Plottables.Marker;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Marker</c>.</summary>
public sealed partial class MarkerPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Marker>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Marker</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Marker o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Marker.X", AsNumber(values), x => o.X = x, () => o.X);
        Expect(problems, "Marker.Y", AsNumber(values), x => o.Y = x, () => o.Y);
        Expect(problems, "Marker.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "Marker.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Marker.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "Marker.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "Marker.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "Marker.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "Marker.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "Marker.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "Marker.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "Marker.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "Marker.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "Marker.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "Marker.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "Marker.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "Marker.Size", AsSingle(values), x => o.Size = x, () => o.Size);
        Expect(problems, "Marker.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Expect(problems, "Marker.Shape", Member<MarkerShape>(values), x => o.Shape = x, () => o.Shape);
        Expect(problems, "Marker.Color", Tint(values), x => o.Color = x, () => o.Color);
    }
}
