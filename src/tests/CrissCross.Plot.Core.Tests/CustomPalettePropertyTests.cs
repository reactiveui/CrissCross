// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Colormaps;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CustomPalette</c>.</summary>
public sealed class CustomPalettePropertyTests
{
    /// <summary>Checks color maps and palettes made from colors give those colors back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MadeColorSets_GiveTheirColors()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of), static input =>
        {
            var (red, green, blue) = input;
            Color[] colors = [new(red, green, blue), new(blue, red, green)];
            IColormap[] made = [new CustomPalette(colors, "made"), new CustomInterpolated(colors), Colormap.FromColors(colors)];
            var ok = made[0].Name == "made" && made[1].Name.Length > 0;
            foreach (var map in made)
            {
                ok &= map.GetColor(0).Equals(colors[0]) && map.GetColor(1).Equals(colors[1]);
            }

            return ok && Colors.Category10[0].Equals(new Palettes.Category10().Colors[0]) && Colors.Category20[0].Equals(new Palettes.Category20().Colors[0])
                && Colors.ColorblindFriendly[0].Alpha == byte.MaxValue && Colors.ColorblindFriendlyDark[0].Alpha == byte.MaxValue
                && Palette.Default.Colors.Length > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
