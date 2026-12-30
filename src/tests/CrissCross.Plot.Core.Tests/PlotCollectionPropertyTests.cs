// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PlotCollection</c>.</summary>
public sealed partial class PlotCollectionPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<ArrowStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>ArrowStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(ArrowStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "ArrowStyle.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "ArrowStyle.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "ArrowStyle.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "ArrowStyle.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "ArrowStyle.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "ArrowStyle.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "ArrowStyle.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "ArrowStyle.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "ArrowStyle.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "ArrowStyle.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "ArrowStyle.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "ArrowStyle.Anchor", Member<ArrowAnchor>(values), x => o.Anchor = x, () => o.Anchor);
        Expect(problems, "ArrowStyle.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "ArrowStyle.ArrowWidth", AsSingle(values), x => o.ArrowWidth = x, () => o.ArrowWidth);
        Expect(problems, "ArrowStyle.ArrowheadAxisLength", AsSingle(values), x => o.ArrowheadAxisLength = x, () => o.ArrowheadAxisLength);
        Expect(problems, "ArrowStyle.ArrowheadLength", AsSingle(values), x => o.ArrowheadLength = x, () => o.ArrowheadLength);
        Expect(problems, "ArrowStyle.ArrowheadWidth", AsSingle(values), x => o.ArrowheadWidth = x, () => o.ArrowheadWidth);
        Expect(problems, "ArrowStyle.MinimumLength", AsSingle(values), x => o.MinimumLength = x, () => o.MinimumLength);
        Expect(problems, "ArrowStyle.MaximumLength", AsSingle(values), x => o.MaximumLength = x, () => o.MaximumLength);
        Expect(problems, "ArrowStyle.Offset", AsSingle(values), x => o.Offset = x, () => o.Offset);
    }
}
