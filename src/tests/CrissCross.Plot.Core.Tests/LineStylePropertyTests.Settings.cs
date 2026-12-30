// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using SKStrokeCap = SkiaSharp.SKStrokeCap;
using SKStrokeJoin = SkiaSharp.SKStrokeJoin;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>LineStyle</c>.</summary>
public sealed partial class LineStylePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LineStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>LineStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(LineStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LineStyle.Width", AsSingle(values), x => o.Width = x, () => o.Width);
        Expect(problems, "LineStyle.Hairline", values.Flag, x => o.Hairline = x, () => o.Hairline);
        Expect(problems, "LineStyle.HandDrawn", values.Flag, x => o.HandDrawn = x, () => o.HandDrawn);
        Expect(problems, "LineStyle.HandDrawnSegmentLength", AsNumber(values), x => o.HandDrawnSegmentLength = x, () => o.HandDrawnSegmentLength);
        Expect(problems, "LineStyle.HandDrawnJitter", AsNumber(values), x => o.HandDrawnJitter = x, () => o.HandDrawnJitter);
        Expect(problems, "LineStyle.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "LineStyle.Pattern", Pattern(values), x => o.Pattern = x, () => o.Pattern);
        Expect(problems, "LineStyle.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "LineStyle.AntiAlias", values.Flag, x => o.AntiAlias = x, () => o.AntiAlias);
        Expect(problems, "LineStyle.Rounded", values.Flag, x => o.Rounded = x, () => o.Rounded);
        Expect(problems, "LineStyle.StrokeCap", Member<SKStrokeCap>(values), x => o.StrokeCap = x, () => o.StrokeCap);
        Expect(problems, "LineStyle.StrokeJoin", Member<SKStrokeJoin>(values), x => o.StrokeJoin = x, () => o.StrokeJoin);
        Expect(problems, "LineStyle.StrokeMiter", AsSingle(values), x => o.StrokeMiter = x, () => o.StrokeMiter);
    }
}
