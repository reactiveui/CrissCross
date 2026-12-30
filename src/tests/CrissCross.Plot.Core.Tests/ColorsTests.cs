// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Colors</c>.</summary>
public sealed class ColorsTests
{
    /// <summary>Checks the data background fills the data area and nothing else, and the figure background the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Backgrounds_FillTheirOwnAreas()
    {
        using var data = Picture.Blank();
        using var figure = Picture.Blank();
        data.DataBackground!.Color = DrawnStyleCases.Ink;
        figure.FigureBackground!.Color = DrawnStyleCases.Ink;
        figure.DataBackground!.Color = Colors.White;
        var inner = Picture.Of(data);
        var outer = Picture.Of(figure);
        var area = inner.Find(DrawnStyleCases.Ink);
        await Assert.That(inner.Outside(DrawnStyleCases.Ink)).IsEqualTo(0);
        await Assert.That(Math.Abs(area.First - (Picture.Data * Picture.Data))).IsLessThanOrEqualTo(Picture.Data * DrawnStyleCases.Rounding);
        await Assert.That(outer.Outside(DrawnStyleCases.Ink)).IsGreaterThan(0);
        await Assert.That(outer.Find(DrawnStyleCases.Ink).First + area.First).IsLessThanOrEqualTo((Picture.Side * Picture.Side) + (Picture.Data * DrawnStyleCases.Rounding));
    }

    /// <summary>Checks the palette arrays on <see cref="Colors"/> and the numbered colors follow their palettes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedPaletteColors_MatchTheirPalettes()
    {
        Color[] numbered = [Colors.C0, Colors.C1, Colors.C2, Colors.C3, Colors.C4, Colors.C5, Colors.C6, Colors.C7, Colors.C8, Colors.C9];

        await Assert.That(numbered).IsEquivalentTo(new Palettes.Category10().Colors);
        await Assert.That(Colors.Category10).IsEquivalentTo(new Palettes.Category10().Colors);
        await Assert.That(Colors.Category20).IsEquivalentTo(new Palettes.Category20().Colors);
        await Assert.That(Colors.ColorblindFriendly).IsEquivalentTo(new Palettes.ColorblindFriendly().Colors);
        await Assert.That(Colors.ColorblindFriendlyDark).IsEquivalentTo(new Palettes.ColorblindFriendlyDark().Colors);
        await Assert.That(Colors.ScottPlotPurple).IsEqualTo(Color.FromHex("#67217a"));
        await Assert.That(Colors.ScottPlotPink).IsEqualTo(Color.FromHex("#9a4993"));
    }
}
