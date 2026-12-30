// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Palettes;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.FamilyCases;
using static CrissCross.Plot.Core.Tests.ShapeCatalogueCases;
using BoxPlot = CrissCross.Plot.Plottables.BoxPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>
/// Checks the colors of each palette and that a color is chosen by going round them. The Nord palettes are compared
/// with the Nord documentation (https://www.nordtheme.com/docs/colors-and-palettes), Amber with the amber swatches
/// of Material Design, and Dark Pastel with the Set2 scheme of ColorBrewer. The other palettes have no outside
/// source here, so their colors are pinned.
/// </summary>
public sealed class PalettePropertyTests
{
    /// <summary>The largest index tried.</summary>
    private const int LargestIndex = 1_000;

    /// <summary>Checks the four Nord groups against the documented colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PolarNight_SnowStorm_Frost_AndAurora_MatchNord()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, LargestIndex], static index =>
        {
            PolarNight night = new();
            SnowStorm snow = new();
            Frost frost = new();
            Aurora aurora = new();
            return Goes(night.Colors, night.GetColor(index), index, "2e3440 3b4252 434c5e 4c566a")
                && Goes(snow.Colors, snow.GetColor(index), index, "d8dee9 e5e9f0 eceff4")
                && Goes(frost.Colors, frost.GetColor(index), index, "8fbcbb 88c0d0 81a1c1 5e81ac")
                && Goes(aurora.Colors, aurora.GetColor(index), index, "bf616a d08770 ebcb8b a3be8c b48ead")
                && Drawn.Of(night.Name, snow.Name, frost.Name, aurora.Name) == Drawn.Of("Polar Night", "Snow Storm", "Frost", "Aurora")
                && Sourced("arcticicestudio/nord", night.Description, snow.Description, frost.Description, aurora.Description);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks Amber against Material Design and Dark Pastel against ColorBrewer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Amber_AndDarkPastel_MatchTheirSources()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, LargestIndex], static index =>
        {
            Amber amber = new();
            DarkPastel pastel = new();
            return Goes(amber.Colors, amber.GetColor(index), index, "ff6f00 ff8f00 ffa000 ffb300 ffc107")
                && Goes(pastel.Colors, pastel.GetColor(index), index, "66c2a5 fc8d62 8da0cb e78ac3 a6d854 ffd92f e5c494 b3b3b3")
                && amber.Name == "Amber" && amber.Description.Length == 0
                && pastel.Name == "Dark Pastel" && Sourced("colorbrewer2", pastel.Description);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the palettes taken from other projects keep their colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Microcharts_Nord_OneHalf_OneHalfDark_AndPenumbra_KeepTheirColors()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, LargestIndex], static index =>
        {
            Microcharts charts = new();
            Nord nord = new();
            OneHalf light = new();
            OneHalfDark dark = new();
            Penumbra penumbra = new();
            return Goes(charts.Colors, charts.GetColor(index), index, "266489 68b9c0 90d585 f3c151 f37f64 424856 8f97a4 dac096 76846e dabfaf a65b69 97a69d")
                && Goes(nord.Colors, nord.GetColor(index), index, "bf616a a3be8c ebcb8b 81a1c1 b48ead 88c0d0 e5e9f0")
                && Goes(light.Colors, light.GetColor(index), index, "383a42 e4564a 50a14f c18402 0084bc a626a4 0897b3")
                && Goes(dark.Colors, dark.GetColor(index), index, "e06c75 98c379 e5c07b 61aff0 c678dd 56b6c2 dcdfe4")
                && Goes(penumbra.Colors, penumbra.GetColor(index), index, "cb7459 a38f2d 46a473 00a0be 7e87d6 bd72a8")
                && Drawn.Of(charts.Name, nord.Name, light.Name, dark.Name) == Drawn.Of("Microcharts", "Nord", "One Half", "One Half (Dark)") && penumbra.Name == "Penumbra"
                && Sourced("Microcharts", charts.Description) && Sourced("nord-conemu", nord.Description)
                && Sourced("sonph/onehalf", light.Description, dark.Description) && Sourced("nealmckee/penumbra", penumbra.Description);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the palettes made for this library keep their colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LightOcean_LightSpectrum_PastelWheel_AndTsitsulin_KeepTheirColors()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, LargestIndex], static index =>
        {
            LightOcean ocean = new();
            LightSpectrum spectrum = new();
            PastelWheel wheel = new();
            Tsitsulin tsitsulin = new();
            return Goes(ocean.Colors, ocean.GetColor(index), index, "dfedd9 dbecdc dbede4 daeeec daeef3 dae6f2 dadef1 dedaee e5daed")
                && Goes(spectrum.Colors, spectrum.GetColor(index), index, "fce5e6 fff8e7 fffce8 eff5e4 e7f2e6 ddf0f5 e6f2fc e6eaf7 eee0f0")
                && Goes(wheel.Colors, wheel.GetColor(index), index, "f8c5c7 fadec3 fbf6c4 e1ecc8 d7e8cb daebd7 d9eef3 cadbed c7d2e6 d4d1e5 e8d3e6 f8c7de")
                && Goes(tsitsulin.Colors, tsitsulin.GetColor(index), index, TsitsulinColors())
                && Drawn.Of(ocean.Name, spectrum.Name, wheel.Name, tsitsulin.Name) == Drawn.Of("Light ocean", "Light spectrum", "Pastel wheel", "Xgfs 25")
                && Sourced("Arthurits", ocean.Description, spectrum.Description, wheel.Description, tsitsulin.Description);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the palettes without a description keep their colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Building_Nero_Redness_AndSummerSplash_KeepTheirColors()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, LargestIndex], static index =>
        {
            Building building = new();
            Nero nero = new();
            Redness redness = new();
            SummerSplash splash = new();
            return Goes(building.Colors, building.GetColor(index), index, "ff6f00 ff8f00 ffa000 ffb300 ffc107")
                && Goes(nero.Colors, nero.GetColor(index), index, "013a20 478c5c 94c973 bacc81 cdd193")
                && Goes(redness.Colors, redness.GetColor(index), index, "ff0000 ff4f00 ffa900 900303 ff8181")
                && Goes(splash.Colors, splash.GetColor(index), index, "05445e 189ab4 75e6da d4f1f4")
                && Drawn.Of(building.Name, nero.Name, redness.Name, splash.Name) == Drawn.Of("Building", "Nero", "Redness", "Summer Splash")
                && building.Description.Length + nero.Description.Length + redness.Description.Length + splash.Description.Length == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a palette repeats its colors in order, and says what it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Palettes_RepeatTheirColors()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, SamplePalettes.Length - 1], Gen.Int[0, FamilyCases.MaximumIndex], Drawn.Of), static input =>
        {
            var palette = SamplePalettes[input.First];
            var index = input.Second;
            return palette.Colors.Length > 1
                && palette.GetColor(index) == palette.Colors[index % palette.Colors.Length]
                && palette.GetColor(index + palette.Colors.Length) == palette.GetColor(index)
                && palette.Name.Length > 0
                && palette.Description is not null;
        });

        var names = new HashSet<string>(Array.ConvertAll(SamplePalettes, static palette => palette.Name), StringComparer.Ordinal);

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(names.Count).IsEqualTo(SamplePalettes.Length);
        await Assert.That(Array.TrueForAll(Palette.GetPalettes(), static palette => Array.Exists(SamplePalettes, made => made.GetType() == palette.GetType()))).IsTrue();
    }

    /// <summary>Checks every palette repeats its colors, and can be listed, inverted and copied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Palettes_RepeatTheirColors_ShapeCatalogue()
    {
        var palettes = Palette.GetPalettes();
        var inputs = Gen.Select(Gen.Int[0, palettes.Length - 1], Gen.Int[0, ShapeCatalogueCases.Positions], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, input =>
        {
            var (index, position) = input;
            var palette = palettes[index];
            var count = palette.Colors.Length;
            var expected = palette.Colors[position % count];
            var listed = palette.GetColors(position);
            var copy = Palette.FromColors(palette.Colors);
            return count > 0
                && palette.Count() == count
                && palette.GetColor(position) == expected
                && listed.Length == position
                && Repeats(listed, palette.Colors)
                && palette.Inverted().GetColor(position) == expected.Inverted()
                && palette.InvertedHue().GetColor(position) == expected.InvertedHue()
                && palette.Inverted().Name == $"{palette.Name} (inverted)"
                && palette.InvertedHue().Name == $"{palette.Name} (inverted hue)"
                && copy.GetColor(position) == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);

        var names = new HashSet<string>(Array.ConvertAll(palettes, static palette => palette.Name), StringComparer.Ordinal);
        await Assert.That(names.Count).IsEqualTo(palettes.Length);
        await Assert.That(Array.TrueForAll(palettes, static palette => palette.Description is not null)).IsTrue();
    }

    /// <summary>
    /// Checks a shown <c>BoxPlot</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<BoxPlot>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets the twenty five colors of the Tsitsulin palette.</summary>
    /// <returns>The colors in hexadecimal.</returns>
    private static string TsitsulinColors() =>
        "ebac23 b80058 008cf9 006e00 00bbad d163e6 b24502 ff9287 5954d6 00c6f8 878500 00a76c "
        + "f6da9c ff5caa 8accff 4bff4b 6efff4 edc1f5 feae7c ffc8c3 bdbbef bdf2ff fffc43 65ffc8 aaaaaa";

    /// <summary>Checks a palette has the colors given and picks one by going round them.</summary>
    /// <param name="colors">The colors of the palette.</param>
    /// <param name="chosen">The color chosen for the index.</param>
    /// <param name="index">The index.</param>
    /// <param name="expected">The expected colors in hexadecimal.</param>
    /// <returns>Whether they match.</returns>
    private static bool Goes(Color[] colors, Color chosen, int index, string expected)
    {
        var wanted = expected.Split(' ');
        if (colors.Length != wanted.Length || chosen != Color.FromHex($"#{wanted[index % wanted.Length]}"))
        {
            return false;
        }

        for (var at = 0; at < wanted.Length; at++)
        {
            if (colors[at] != Color.FromHex($"#{wanted[at]}"))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks each description names a source.</summary>
    /// <param name="source">The source.</param>
    /// <param name="descriptions">The descriptions.</param>
    /// <returns>Whether each names it.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Sourced(string source, params string[] descriptions) =>
        Array.TrueForAll(descriptions, description => description.Contains(source, StringComparison.Ordinal));
}
