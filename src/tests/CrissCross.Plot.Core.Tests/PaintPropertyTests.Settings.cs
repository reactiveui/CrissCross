// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using SKPaintStyle = SkiaSharp.SKPaintStyle;
using SKStrokeCap = SkiaSharp.SKStrokeCap;
using SKStrokeJoin = SkiaSharp.SKStrokeJoin;
using SKTextAlign = SkiaSharp.SKTextAlign;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Paint</c>.</summary>
public sealed partial class PaintPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Paint>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Paint</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Paint o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Paint.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "Paint.IsStroke", values.Flag, x => o.IsStroke = x, () => o.IsStroke);
        Expect(problems, "Paint.StrokeWidth", AsSingle(values), x => o.StrokeWidth = x, () => o.StrokeWidth);
        Expect(problems, "Paint.IsAntialias", values.Flag, x => o.IsAntialias = x, () => o.IsAntialias);
        Expect(problems, "Paint.StrokeMiter", AsSingle(values), x => o.StrokeMiter = x, () => o.StrokeMiter);
        Expect(problems, "Paint.TextSize", AsSingle(values), x => o.TextSize = x, () => o.TextSize);
        Expect(problems, "Paint.TextAlign", Member<HorizontalAlignment>(values), x => o.TextAlign = x, () => o.TextAlign);
        Expect(problems, "Paint.SubpixelText", values.Flag, x => o.SubpixelText = x, () => o.SubpixelText);
        Expect(problems, "Paint.Bold", values.Flag, x => o.Bold = x, () => o.Bold);
        Expect(problems, "Paint.SKTextAlign", Member<SKTextAlign>(values), x => o.SKTextAlign = x, () => o.SKTextAlign);
        Expect(problems, "Paint.SKStrokeCap", Member<SKStrokeCap>(values), x => o.SKStrokeCap = x, () => o.SKStrokeCap);
        Expect(problems, "Paint.SKStrokeJoin", Member<SKStrokeJoin>(values), x => o.SKStrokeJoin = x, () => o.SKStrokeJoin);
        Expect(problems, "Paint.SKPaintStyle", Member<SKPaintStyle>(values), x => o.SKPaintStyle = x, () => o.SKPaintStyle);
    }
}
