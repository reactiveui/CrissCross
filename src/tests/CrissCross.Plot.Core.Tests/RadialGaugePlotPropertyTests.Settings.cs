// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using RadialGaugePlot = CrissCross.Plot.Plottables.RadialGaugePlot;
using SKStrokeCap = SkiaSharp.SKStrokeCap;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>RadialGaugePlot</c>.</summary>
public sealed partial class RadialGaugePlotPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<RadialGaugePlot>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>RadialGaugePlot</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(RadialGaugePlot o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "RadialGaugePlot.MaximumAngle", AsNumber(values), x => o.MaximumAngle = x, () => o.MaximumAngle);
        Expect(problems, "RadialGaugePlot.CircularBackground", values.Flag, x => o.CircularBackground = x, () => o.CircularBackground);
        Expect(problems, "RadialGaugePlot.BackgroundTransparencyFraction", AsNumber(values), x => o.BackgroundTransparencyFraction = x, () => o.BackgroundTransparencyFraction);
        Expect(problems, "RadialGaugePlot.Clockwise", values.Flag, x => o.Clockwise = x, () => o.Clockwise);
        Expect(problems, "RadialGaugePlot.GaugeMode", Member<RadialGaugeMode>(values), x => o.GaugeMode = x, () => o.GaugeMode);
        Expect(problems, "RadialGaugePlot.OrderInsideOut", values.Flag, x => o.OrderInsideOut = x, () => o.OrderInsideOut);
        Expect(problems, "RadialGaugePlot.LabelPositionFraction", AsNumber(values), x => o.LabelPositionFraction = x, () => o.LabelPositionFraction);
        Expect(problems, "RadialGaugePlot.StartingAngle", AsSingle(values), x => o.StartingAngle = x, () => o.StartingAngle);
        Expect(problems, "RadialGaugePlot.SpaceFraction", AsNumber(values), x => o.SpaceFraction = x, () => o.SpaceFraction);
        Expect(problems, "RadialGaugePlot.FontSizeFraction", AsNumber(values), x => o.FontSizeFraction = x, () => o.FontSizeFraction);
        Expect(problems, "RadialGaugePlot.ShowLevels", values.Flag, x => o.ShowLevels = x, () => o.ShowLevels);
        Expect(problems, "RadialGaugePlot.LevelTextFormat", values.Text, x => o.LevelTextFormat = x, () => o.LevelTextFormat);
        Expect(problems, "RadialGaugePlot.EndCap", Member<SKStrokeCap>(values), x => o.EndCap = x, () => o.EndCap);
        Expect(problems, "RadialGaugePlot.StartCap", Member<SKStrokeCap>(values), x => o.StartCap = x, () => o.StartCap);
        Expect(problems, "RadialGaugePlot.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "RadialGaugePlot.XAxisIndex", values.Whole, x => o.XAxisIndex = x, () => o.XAxisIndex);
        Expect(problems, "RadialGaugePlot.YAxisIndex", values.Whole, x => o.YAxisIndex = x, () => o.YAxisIndex);
    }
}
