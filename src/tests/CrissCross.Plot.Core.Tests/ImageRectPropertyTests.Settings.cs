// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using ImageRect = CrissCross.Plot.Plottables.ImageRect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>ImageRect</c>.</summary>
public sealed partial class ImageRectPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<ImageRect>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a picture fills its rectangle and reports it as its limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageRect_FillsItsRectangle()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(PlottablePlacementCases.Length, PlottablePlacementCases.Length, Gen.Bool, Drawn.Of), static input =>
        {
            var (width, height, smooth) = input;
            using var plot = Picture.Blank();
            using Image square = new(PlottablePlacementCases.Thick, PlottablePlacementCases.Thick, PlottablePlacementCases.Ink);
            var picture = plot.Add.ImageRect(square, new(0, width, 0, height));
            picture.AntiAlias = smooth;
            var ink = Picture.Of(plot).Find(PlottablePlacementCases.Ink);

            return picture.GetAxisLimits().Equals(new(0, width, 0, height))
                && PlottablePlacementCases.Count(picture) == 0
                && Math.Abs(ink.Third - ink.Second - (width * Picture.Unit)) <= PlottablePlacementCases.Rounding
                && Math.Abs(ink.Fifth - ink.Fourth - (height * Picture.Unit)) <= PlottablePlacementCases.Rounding;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>ImageRect</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(ImageRect o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "ImageRect.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "ImageRect.AntiAlias", values.Flag, x => o.AntiAlias = x, () => o.AntiAlias);
    }
}
