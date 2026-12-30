// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SampleImages</c>.</summary>
public sealed class SampleImagesPropertyTests
{
    /// <summary>Checks the read side of location and label shorthands, some of which source cannot name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shorthands_ReadWhatTheyStandFor()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, OptionCases.Most], Gen.Int[1, OptionCases.Most], Drawn.Of), static input =>
        {
            var (x, y) = input;
            using var plot = new Plot();
            Coordinates at = new(x, y);
            Coordinates mirrored = new(at.Y, at.X);
            var marker = plot.Add.Marker(x, y);
            var image = plot.Add.ImageMarker(at, SampleImages.NoiseGrayscale(1, 1, 0));
            var cross = plot.Add.Crosshair(x, y);
            var segment = plot.Add.Line(at, mirrored);
            var heatmap = plot.Add.Heatmap(new RectangularGrid<double>([[0, x], [y, 0]]));
            Colormaps.Turbo turbo = new();
            heatmap.Colormap = turbo;
            var slice = new PieSlice { Label = "slice" };

            return marker.Location.Equals(at) && image.Location.Equals(at) && cross.Position.Equals(at) && segment.Line.Start.Equals(at)
                && ReferenceEquals(heatmap.Colormap, turbo)
                && ((IHasLabel)slice).LabelStyle.Text == "slice" && OlderCalls.Padding(new()).CompareTo(0) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the sample pictures have the size asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SamplePictures_HaveTheirSize()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, SharedUtilityMemberCases.Side], Gen.Int[1, SharedUtilityMemberCases.Side], Gen.Int, Drawn.Of), static input =>
        {
            var (width, height, seed) = input;
            using var noise = SampleImages.NoiseGrayscale(width, height, seed);
            using var plain = SampleImages.NoiseGrayscale(width, height);
            using var logo = SampleImages.ScottPlotLogo(width, height);
            using var words = SampleImages.NoisyText("abc", width, height);
            return noise.Width == width && plain.Height == height && logo.Width == width && words.Height == height;
        });
        using var picture = SampleImages.MonaLisa();
        using var logoDefault = SampleImages.ScottPlotLogo();
        using var logoWide = SampleImages.ScottPlotLogo(SharedUtilityMemberCases.Side);

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(picture.Width).IsGreaterThan(0);
        await Assert.That(logoWide.Width).IsEqualTo(SharedUtilityMemberCases.Side);
        await Assert.That(logoDefault.Height).IsEqualTo(logoWide.Height);
    }
}
