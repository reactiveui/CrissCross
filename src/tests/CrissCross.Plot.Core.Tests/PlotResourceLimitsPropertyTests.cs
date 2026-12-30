// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks every limit can be chosen, both for the application and for one operation, and is honoured.</summary>
/// <remarks>The default limits are shared by the whole application, so these tests run on their own.</remarks>
public sealed partial class PlotResourceLimitsPropertyTests
{
    /// <summary>A side no computer can hold a square of.</summary>
    private const int HugeSide = 1_000_000;

    /// <summary>Checks everything that makes a picture takes limits of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EveryPictureMaker_TakesItsOwnLimits()
    {
        var folder = Directory.CreateTempSubdirectory();
        var path = Path.Combine(folder.FullName, "picture.png");
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, Side], Gen.Int[1, Side], Drawn.Of), input =>
        {
            var (width, height) = input;
            var limits = new PlotResourceLimits { MaximumImagePixels = width * height };
            var taller = height + 1;
            using var source = Colormap.GetImage(new Colormaps.Viridis(), width, height, limits);
            return Draws(() => SampleImages.NoiseGrayscale(width, height, 1, limits))
                && Draws(() => SampleImages.ScottPlotLogo(width, height, limits))
                && Draws(() => source.Resized(width, height, false, limits))
                && new Multiplot().SavePng(path, width, height, limits) is not null
                && Refuses(() => new Multiplot().SavePng(path, width, taller, limits))
                && Refuses(() => Colormap.GetImage(new Colormaps.Viridis(), width, taller, limits))
                && Refuses(() => SampleImages.NoiseGrayscale(width, taller, 1, limits))
                && Refuses(() => SampleImages.ScottPlotLogo(width, taller, limits))
                && Refuses(() => SampleImages.NoisyText("a", width, taller, limits))
                && Refuses(() => source.Resized(width, taller, false, limits));
        });
        folder.Delete(true);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a size the drawing library cannot hold is reported with its width and height, once no limit stops it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImpossibleSurfaces_SayTheirSize()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[HugeSide, int.MaxValue], Gen.Int[HugeSide, int.MaxValue], Drawn.Of), static input =>
        {
            var (width, height) = input;
            var lifted = new PlotResourceLimits { MaximumImagePixels = int.MaxValue };
            using var plot = new Plot { ResourceLimits = lifted };
            var across = width.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var up = height.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return Says(() => Drawing.CreateSurface(width, height, lifted), across, up)
                && Says(() => plot.GetImage(width, height), across, up)
                && Says(() => new Image(width, height, Colors.Black, lifted), across, up)
                && Says(() => new Multiplot().Render(width, height, lifted), across, up);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks data near the ends of the number line still gives a view that can be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnormousData_GivesAFiniteView()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, 7], Gen.Bool, Drawn.Of), static input =>
        {
            var (tenths, same) = input;
            var huge = double.MaxValue / LimitCases.Far * tenths;
            using var plot = new Plot();
            _ = plot.Add.Marker(-huge, -huge);
            _ = plot.Add.Marker(same ? -huge : huge, same ? -huge : huge);
            plot.Axes.AutoScale();
            var limits = plot.Axes.GetLimits();
            var other = plot.Axes.AutoScaler.GetAxisLimits(plot, plot.Axes.Bottom, plot.Axes.Left);
            return limits.IsReal && limits.HasArea && other.IsReal && other.HasArea && Math.Abs(limits.Left) <= PlotResourceLimits.MaximumViewCoordinate * LimitCases.Half;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a saved file is read within the limits given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PictureFiles_AndLegends_AreHeldToTheLimit()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png");
        string label = new('x', Side);
        using (Image picture = new(Side, Side))
        {
            _ = picture.SavePng(path);
        }

        var checks = PropertyCheck.Holds(Gen.Int[1, (Side * Side) - 1], most =>
        {
            var limits = new PlotResourceLimits { MaximumImagePixels = most };
            using var plot = new Plot { ResourceLimits = limits };
            plot.Add.Marker(0, 0).LegendText = label;
            return Refuses(() => new Image(path, limits)) && Refuses(plot.GetLegendImage);
        });
        File.Delete(path);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets whether a request fails saying both numbers.</summary>
    /// <param name="request">The request.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>Whether it did.</returns>
    private static bool Says(Func<object> request, string width, string height)
    {
        try
        {
            _ = request();
            return false;
        }
        catch (InvalidOperationException error)
        {
            return error.Message.Contains(width, StringComparison.Ordinal) && error.Message.Contains(height, StringComparison.Ordinal);
        }
    }
}
