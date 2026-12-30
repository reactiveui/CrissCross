// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GuardCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using Annotation = CrissCross.Plot.Plottables.Annotation;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Annotation</c>.</summary>
public sealed partial class AnnotationPropertyTests
{
    /// <summary>Checks the things that look at their own visibility paint nothing while hidden. The renderer skips hidden things for the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task HiddenThings_PaintNothing()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[0, GuardCases.Names.Length - 1], static index =>
        {
            using var plot = new Plot();
            var item = PlottableCatalogue.Items[GuardCases.Names[index]][0](plot);
            plot.RenderInMemory(GuardCases.Side, GuardCases.Side);
            item.IsVisible = false;
            return !HidesItself.Contains(item.GetType()) || !GuardCases.Paints(plot, item.Render);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>Annotation</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Annotation o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Annotation.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Annotation.Text", values.Text, x => o.Text = x, () => o.Text);
        Expect(problems, "Annotation.Alignment", Member<Alignment>(values), x => o.Alignment = x, () => o.Alignment);
        Expect(problems, "Annotation.PixelOffset", Offset(values), x => o.PixelOffset = x, () => o.PixelOffset);
        Expect(problems, "Annotation.OffsetX", AsSingle(values), x => o.OffsetX = x, () => o.OffsetX);
        Expect(problems, "Annotation.OffsetY", AsSingle(values), x => o.OffsetY = x, () => o.OffsetY);
        Expect(problems, "Annotation.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "Annotation.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "Annotation.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "Annotation.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "Annotation.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "Annotation.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "Annotation.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "Annotation.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "Annotation.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "Annotation.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "Annotation.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "Annotation.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "Annotation.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "Annotation.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "Annotation.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "Annotation.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "Annotation.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "Annotation.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "Annotation.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "Annotation.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "Annotation.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "Annotation.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "Annotation.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "Annotation.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "Annotation.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "Annotation.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "Annotation.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "Annotation.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "Annotation.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "Annotation.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "Annotation.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "Annotation.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "Annotation.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "Annotation.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "Annotation.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "Annotation.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "Annotation.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "Annotation.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>Annotation</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(Annotation o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Annotation.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "Annotation.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "Annotation.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "Annotation.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "Annotation.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "Annotation.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
