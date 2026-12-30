// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableSettingDrawingCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using ImageMarker = CrissCross.Plot.Plottables.ImageMarker;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>ImageMarker</c>.</summary>
public sealed partial class ImageMarkerPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<ImageMarker>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks smoothing blends neighboring colors of a stretched picture, and no smoothing keeps them apart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageRect_AndImageMarker_AntiAliasBlendsColors()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[2, PlottableSettingDrawingCases.Span], Gen.Bool, Drawn.Of), static input =>
        {
            var (half, smooth) = input;
            var colors = new RectangularGrid<Color>([[PlottableSettingDrawingCases.Ink, PlottableSettingDrawingCases.Other]]);
            using Image two = new(colors);
            using var rectPlot = Picture.Blank();
            using var markerPlot = Picture.Blank();
            var rectangle = rectPlot.Add.ImageRect(two, new(-half, half, -half, half));
            rectangle.AntiAlias = smooth;
            var marker = markerPlot.Add.ImageMarker(new(0, 0), two);
            marker.Scale = half * (float)PlottableSettingDrawingCases.Tenth;
            marker.AntiAlias = smooth;

            return Blends(Picture.Of(rectPlot)) == smooth && Blends(Picture.Of(markerPlot)) == smooth;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>ImageMarker</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(ImageMarker o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "ImageMarker.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "ImageMarker.Scale", AsSingle(values), x => o.Scale = x, () => o.Scale);
        Expect(problems, "ImageMarker.AntiAlias", values.Flag, x => o.AntiAlias = x, () => o.AntiAlias);
    }
}
