// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Box</c>.</summary>
public sealed partial class BoxPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Box>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Box</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Box o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Box.Position", AsNumber(values), x => o.Position = x, () => o.Position);
        Expect(problems, "Box.BoxMin", AsNumber(values), x => o.BoxMin = x, () => o.BoxMin);
        Expect(problems, "Box.BoxMax", AsNumber(values), x => o.BoxMax = x, () => o.BoxMax);
        Expect(problems, "Box.BoxMiddle", (double?)AsNumber(values), x => o.BoxMiddle = x, () => o.BoxMiddle);
        Expect(problems, "Box.WhiskerMin", (double?)AsNumber(values), x => o.WhiskerMin = x, () => o.WhiskerMin);
        Expect(problems, "Box.WhiskerMax", (double?)AsNumber(values), x => o.WhiskerMax = x, () => o.WhiskerMax);
        Expect(problems, "Box.Width", AsNumber(values), x => o.Width = x, () => o.Width);
        Expect(problems, "Box.WhiskerSizeFraction", AsNumber(values), x => o.WhiskerSizeFraction = x, () => o.WhiskerSizeFraction);
        Expect(problems, "Box.Orientation", Member<Orientation>(values), x => o.Orientation = x, () => o.Orientation);
        Expect(problems, "Box.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Box.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "Box.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "Box.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "Box.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "Box.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "Box.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Box.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Box.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Box.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Box.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Box.LineColor", Tint(values), () => o.LineStyle.Color);
    }
}
