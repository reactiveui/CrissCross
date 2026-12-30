// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IMultiplotExtensions</c>.</summary>
public sealed partial class IMultiplotExtensionsPropertyTests
{
    /// <summary>Checks stacked plots lose their inner edges, and a drawn picture tells which plot is at a pixel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CollapseVerticallyAndGetPlotAtPixel_JoinStackedPlots()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Two, Four], static input =>
        {
            var multiplot = new Multiplot();
            multiplot.AddPlots(input);
            multiplot.CollapseVertically();
            using var image = multiplot.Render(PictureSide, PictureSide * input);
            var plots = multiplot.GetPlots();
            var right = true;
            for (var i = 0; i < input; i++)
            {
                right &= ReferenceEquals(multiplot.GetPlotAtPixel(new((float)PictureSide / Two, (i * PictureSide) + ((float)PictureSide / Two))), plots[i]);
                right &= i == 0 || plots[i].Axes.Top.MaximumSize < plots[0].Axes.Top.MaximumSize;
                right &= i == input - 1 || plots[i].Axes.Bottom.MaximumSize < plots[^1].Axes.Bottom.MaximumSize;
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the picture and the saved file have the asked size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderAndSavePng_MakeThePictureOfTheSize()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[Reach, PictureSide], Gen.Int[Reach, PictureSide], static (a, b) => new Pixel(a, b)), static input =>
        {
            var multiplot = new Multiplot();
            multiplot.AddPlots(Two);
            var width = (int)input.X;
            var height = (int)input.Y;
            using var picture = multiplot.Render(width, height);
            var path = Path.Combine(Path.GetTempPath(), $"{Path.GetRandomFileName()}.png");
            var saved = multiplot.SavePng(path, width, height);
            using var read = new Image(path);
            File.Delete(path);
            return picture.Width == width && picture.Height == height && read.Width == width && read.Height == height && saved.Path == path;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
