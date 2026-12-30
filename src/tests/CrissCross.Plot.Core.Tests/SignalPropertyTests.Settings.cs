// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Signal = CrissCross.Plot.Plottables.Signal;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Signal</c>.</summary>
public sealed partial class SignalPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Signal>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Signal</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Signal o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Signal.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Signal.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "Signal.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "Signal.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "Signal.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "Signal.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "Signal.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "Signal.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "Signal.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "Signal.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "Signal.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "Signal.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "Signal.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "Signal.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "Signal.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Signal.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Signal.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Signal.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Signal.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Signal.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "Signal.MinRenderIndex", values.Whole, x => o.MinRenderIndex = x, () => o.MinRenderIndex);
        Expect(problems, "Signal.MaxRenderIndex", values.Whole, x => o.MaxRenderIndex = x, () => o.MaxRenderIndex);
        Expect(problems, "Signal.MaximumMarkerSize", AsSingle(values), x => o.MaximumMarkerSize = x, () => o.MaximumMarkerSize);
        Expect(problems, "Signal.AlwaysUseLowDensityMode", values.Flag, x => o.AlwaysUseLowDensityMode = x, () => o.AlwaysUseLowDensityMode);
        Expect(problems, "Signal.Color", Tint(values), x => o.Color = x, () => o.Color);
    }
}
