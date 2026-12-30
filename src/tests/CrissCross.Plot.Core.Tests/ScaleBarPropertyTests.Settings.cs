// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using ScaleBar = CrissCross.Plot.Plottables.ScaleBar;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>ScaleBar</c>.</summary>
public sealed partial class ScaleBarPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<ScaleBar>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>ScaleBar</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(ScaleBar o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "ScaleBar.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "ScaleBar.EdgePadding", Padding(values), x => o.EdgePadding = x, () => o.EdgePadding);
        Expect(problems, "ScaleBar.LabelPadding", Padding(values), x => o.LabelPadding = x, () => o.LabelPadding);
        Expect(problems, "ScaleBar.Width", AsNumber(values), x => o.Width = x, () => o.Width);
        Expect(problems, "ScaleBar.Height", AsNumber(values), x => o.Height = x, () => o.Height);
        Expect(problems, "ScaleBar.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "ScaleBar.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "ScaleBar.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "ScaleBar.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "ScaleBar.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "ScaleBar.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "ScaleBar.XLabel", values.Text, x => o.XLabel = x, () => o.XLabel);
        Expect(problems, "ScaleBar.YLabel", values.Text, x => o.YLabel = x, () => o.YLabel);
    }
}
