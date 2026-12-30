// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Rectangle = CrissCross.Plot.Plottables.Rectangle;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Rectangle</c>.</summary>
public sealed partial class RectanglePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Rectangle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Rectangle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Rectangle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Rectangle.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Rectangle.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Rectangle.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Rectangle.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Rectangle.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Rectangle.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Rectangle.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "Rectangle.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "Rectangle.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "Rectangle.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "Rectangle.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "Rectangle.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "Rectangle.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "Rectangle.X1", AsNumber(values), x => o.X1 = x, () => o.X1);
        Expect(problems, "Rectangle.X2", AsNumber(values), x => o.X2 = x, () => o.X2);
        Expect(problems, "Rectangle.Y1", AsNumber(values), x => o.Y1 = x, () => o.Y1);
        Expect(problems, "Rectangle.Y2", AsNumber(values), x => o.Y2 = x, () => o.Y2);
    }
}
