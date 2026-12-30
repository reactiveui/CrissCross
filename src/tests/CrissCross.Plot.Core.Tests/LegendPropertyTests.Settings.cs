// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Legend</c>.</summary>
public sealed partial class LegendPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Legend>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Legend</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Legend o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Legend.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Legend.Alignment", Member<Alignment>(values), x => o.Alignment = x, () => o.Alignment);
        Expect(problems, "Legend.Orientation", Member<Orientation>(values), x => o.Orientation = x, () => o.Orientation);
        Expect(problems, "Legend.Margin", Padding(values), x => o.Margin = x, () => o.Margin);
        Expect(problems, "Legend.Padding", Padding(values), x => o.Padding = x, () => o.Padding);
        Expect(problems, "Legend.SymbolWidth", AsSingle(values), x => o.SymbolWidth = x, () => o.SymbolWidth);
        Expect(problems, "Legend.SymbolHeight", AsSingle(values), x => o.SymbolHeight = x, () => o.SymbolHeight);
        Expect(problems, "Legend.SymbolPadding", AsSingle(values), x => o.SymbolPadding = x, () => o.SymbolPadding);
        Expect(problems, "Legend.InterItemPadding", Padding(values), x => o.InterItemPadding = x, () => o.InterItemPadding);
        Expect(problems, "Legend.TightHorizontalWrapping", values.Flag, x => o.TightHorizontalWrapping = x, () => o.TightHorizontalWrapping);
        Expect(problems, "Legend.ShowItemRectangles_DEBUG", values.Flag, x => o.ShowItemRectangles_DEBUG = x, () => o.ShowItemRectangles_DEBUG);
        Expect(problems, "Legend.SetBestFontOnEachRender", values.Flag, x => o.SetBestFontOnEachRender = x, () => o.SetBestFontOnEachRender);
        Expect(problems, "Legend.FontSize", (float?)AsSingle(values), x => o.FontSize = x, () => o.FontSize);
        Expect(problems, "Legend.FontName", values.Text, x => o.FontName = x, () => o.FontName);
        Expect(problems, "Legend.FontColor", (Color?)Tint(values), x => o.FontColor = x, () => o.FontColor);
        Expect(problems, "Legend.OutlineWidth", AsSingle(values), x => o.OutlineWidth = x, () => o.OutlineWidth);
        Expect(problems, "Legend.OutlinePattern", Pattern(values), x => o.OutlinePattern = x, () => o.OutlinePattern);
        Expect(problems, "Legend.OutlineColor", Tint(values), x => o.OutlineColor = x, () => o.OutlineColor);
        Expect(problems, "Legend.BackgroundColor", Tint(values), x => o.BackgroundColor = x, () => o.BackgroundColor);
        Expect(problems, "Legend.BackgroundHatchColor", Tint(values), x => o.BackgroundHatchColor = x, () => o.BackgroundHatchColor);
        Expect(problems, "Legend.BackgroundHatch", (IHatch)Hatch(values), x => o.BackgroundHatch = x, () => o.BackgroundHatch);
        Expect(problems, "Legend.ShadowColor", Tint(values), x => o.ShadowColor = x, () => o.ShadowColor);
        Expect(problems, "Legend.ShadowOffset", Offset(values), x => o.ShadowOffset = x, () => o.ShadowOffset);
        Expect(problems, "Legend.ShadowAlignment", Member<Alignment>(values), x => o.ShadowAlignment = x, () => o.ShadowAlignment);
        Expect(problems, "Legend.MarkerShapeOverride", (MarkerShape?)Member<MarkerShape>(values), x => o.MarkerShapeOverride = x, () => o.MarkerShapeOverride);
        Expect(problems, "Legend.DisplayPlottableLegendItems", values.Flag, x => o.DisplayPlottableLegendItems = x, () => o.DisplayPlottableLegendItems);
        Expect(problems, "Legend.ShowItemsFromHiddenPlottables", values.Flag, x => o.ShowItemsFromHiddenPlottables = x, () => o.ShowItemsFromHiddenPlottables);
        Expect(problems, "Legend.HiddenItemOpacity", AsNumber(values), x => o.HiddenItemOpacity = x, () => o.HiddenItemOpacity);
    }
}
