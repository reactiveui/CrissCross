// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using PolarAxis = CrissCross.Plot.Plottables.PolarAxis;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>PolarAxis</c>.</summary>
public sealed partial class PolarAxisPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PolarAxis>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>PolarAxis</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PolarAxis o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PolarAxis.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "PolarAxis.Clockwise", values.Flag, x => o.Clockwise = x, () => o.Clockwise);
        Expect(problems, "PolarAxis.StraightLines", values.Flag, x => o.StraightLines = x, () => o.StraightLines);
        Expect(problems, "PolarAxis.ManageAxisLimits", values.Flag, x => o.ManageAxisLimits = x, () => o.ManageAxisLimits);
        Expect(problems, "PolarAxis.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "PolarAxis.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "PolarAxis.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "PolarAxis.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "PolarAxis.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
    }
}
