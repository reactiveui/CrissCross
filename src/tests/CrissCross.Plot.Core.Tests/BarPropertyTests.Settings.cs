// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Bar</c>.</summary>
public sealed partial class BarPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Bar>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Bar</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Bar o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Bar.LabelInvertWhenValueBelow", AsNumber(values), x => o.LabelInvertWhenValueBelow = x, () => o.LabelInvertWhenValueBelow);
        Expect(problems, "Bar.Position", AsNumber(values), x => o.Position = x, () => o.Position);
        Expect(problems, "Bar.Value", AsNumber(values), x => o.Value = x, () => o.Value);
        Expect(problems, "Bar.ValueBase", AsNumber(values), x => o.ValueBase = x, () => o.ValueBase);
        Expect(problems, "Bar.Size", AsNumber(values), x => o.Size = x, () => o.Size);
        Expect(problems, "Bar.Error", AsNumber(values), x => o.Error = x, () => o.Error);
        Expect(problems, "Bar.ErrorSize", AsNumber(values), x => o.ErrorSize = x, () => o.ErrorSize);
        Expect(problems, "Bar.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Bar.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "Bar.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "Bar.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "Bar.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "Bar.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "Bar.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Bar.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Bar.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Bar.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Bar.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Bar.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "Bar.ErrorPositive", values.Flag, x => o.ErrorPositive = x, () => o.ErrorPositive);
        Expect(problems, "Bar.ErrorNegative", values.Flag, x => o.ErrorNegative = x, () => o.ErrorNegative);
        Expect(problems, "Bar.Label", values.Text, x => o.Label = x, () => o.Label);
        Expect(problems, "Bar.LabelOnTop", values.Flag, x => o.LabelOnTop = x, () => o.LabelOnTop);
        Expect(problems, "Bar.ValueLabel", values.Text, x => o.ValueLabel = x, () => o.ValueLabel);
        Expect(problems, "Bar.CenterLabel", values.Flag, x => o.CenterLabel = x, () => o.CenterLabel);
        Expect(problems, "Bar.LabelOffset", AsSingle(values), x => o.LabelOffset = x, () => o.LabelOffset);
        Expect(problems, "Bar.Orientation", Member<Orientation>(values), x => o.Orientation = x, () => o.Orientation);
    }
}
