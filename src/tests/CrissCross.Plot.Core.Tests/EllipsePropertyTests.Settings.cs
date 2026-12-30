// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Ellipse = CrissCross.Plot.Plottables.Ellipse;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Ellipse</c>.</summary>
public sealed partial class EllipsePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Ellipse>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Ellipse</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Ellipse o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Ellipse.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Ellipse.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Ellipse.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Ellipse.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Ellipse.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Ellipse.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Ellipse.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "Ellipse.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "Ellipse.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "Ellipse.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "Ellipse.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "Ellipse.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "Ellipse.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "Ellipse.RadiusX", AsNumber(values), x => o.RadiusX = x, () => o.RadiusX);
        Expect(problems, "Ellipse.RadiusY", AsNumber(values), x => o.RadiusY = x, () => o.RadiusY);
        Expect(problems, "Ellipse.InnerRadiusX", AsNumber(values), x => o.InnerRadiusX = x, () => o.InnerRadiusX);
        Expect(problems, "Ellipse.InnerRadiusY", AsNumber(values), x => o.InnerRadiusY = x, () => o.InnerRadiusY);
        Expect(problems, "Ellipse.IsSector", values.Flag, x => o.IsSector = x, () => o.IsSector);
    }
}
