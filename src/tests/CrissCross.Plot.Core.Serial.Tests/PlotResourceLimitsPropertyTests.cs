// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks every limit can be chosen, both for the application and for one operation, and is honoured.</summary>
/// <remarks>The default limits are shared by the whole application, so these tests run on their own.</remarks>
[TestExecutor<ResourceLimitsExecutor>]
public sealed partial class PlotResourceLimitsPropertyTests
{
    /// <summary>The largest limit tried on lists.</summary>
    private const int Most = 30;

    /// <summary>One half.</summary>
    private const double Half = 0.5;

    /// <summary>Checks a chosen number of histogram bins is allowed and one more is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HistogramBins_AreHeldToTheChosenLimit()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Most], static most =>
        {
            PlotResourceLimits.Default = new();
            var limits = new PlotResourceLimits { MaximumHistogramBins = most };
            double[] atLimit = [0, most];
            double[] past = [0, most + 1];
            var local = Histogram.WithBinCount(most, 0, 1, limits).Counts.Length == most
                && Histogram.WithBinCount(most, atLimit, limits).Counts.Length == most
                && Histogram.WithBinSize(1, 0, most, limits).Counts.Length == most
                && Histogram.WithBinSize(1, atLimit, limits).Counts.Length == most
                && Refuses(() => Histogram.WithBinCount(most + 1, 0, 1, limits))
                && Refuses(() => Histogram.WithBinCount(most + 1, past, limits))
                && Refuses(() => Histogram.WithBinSize(1, 0, most + 1, limits))
                && Refuses(() => Histogram.WithBinSize(1, past, limits));
            PlotResourceLimits.Default = limits;
            return local && Histogram.WithBinCount(most, 0, 1).Counts.Length == most
                && Histogram.WithBinSize(1, atLimit).Counts.Length == most
                && Refuses(() => Histogram.WithBinCount(most + 1, 0, 1))
                && Refuses(() => Histogram.WithBinSize(1, 0, most + 1));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a chosen number of contour levels is allowed and one more is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContourLevels_AreHeldToTheChosenLimit()
    {
        var checks = PropertyCheck.Holds(Gen.Int[2, Most], static most =>
        {
            PlotResourceLimits.Default = new();
            var limits = new PlotResourceLimits { MaximumContourLevels = most };
            var network = new TriangulatedIrregularNetwork([new(0, 0, 0), new(1, 0, most - 1), new(0, 1, 0)]);
            var taller = new TriangulatedIrregularNetwork([new(0, 0, 0), new(1, 0, most), new(0, 1, 0)]);
            var local = network.GetZsByInterval(1, limits).Length == most && Refuses(() => taller.GetZsByInterval(1, limits))
                && network.GetZsByCount(most - 1 - 1, limits).Length <= most && Refuses(() => network.GetZsByCount(most + most, limits));
            PlotResourceLimits.Default = limits;
            var standard = network.GetZsByInterval(1).Length == most && Refuses(() => taller.GetZsByInterval(1));
            PlotResourceLimits.Default = new();
            return local && standard && ContourPlotHonours(limits, most);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a chosen number of range values is allowed and one more is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeValues_AreHeldToTheChosenLimit()
    {
        var checks = PropertyCheck.Holds(Gen.Int[2, Most], static most =>
        {
            PlotResourceLimits.Default = new();
            var limits = new PlotResourceLimits { MaximumRangeValues = most };
            var local = Generate.Range(0, most - 1, 1, limits).Length == most
                && Generate.RangeWithStep(0, most - 1, 1, limits).Length == most
                && Refuses(() => Generate.Range(0, most, 1, limits))
                && Refuses(() => Generate.RangeWithStep(0, most + Half, 1, limits));
            PlotResourceLimits.Default = limits;
            return local && Generate.Range(0, most - 1).Length == most && Refuses(() => Generate.Range(0, most));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a logarithmic axis makes minor ticks up to the chosen number and none past it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorTicks_AreHeldToTheChosenLimit()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Most], static decades =>
        {
            PlotResourceLimits.Default = new();
            var generator = new LogDecadeMinorTickGenerator();
            var spread = new LogMinorTickGenerator();
            double[] majors = [0, 1];
            CoordinateRange view = new(0, decades);
            var wanted = Count(generator.GetMinorTicks(majors, view));
            var between = Count(spread.GetMinorTicks(majors, view));
            generator.ResourceLimits = new() { MaximumMinorTicks = wanted };
            spread.ResourceLimits = new() { MaximumMinorTicks = between };
            var at = Count(generator.GetMinorTicks(majors, view)) == wanted && Count(spread.GetMinorTicks(majors, view)) == between;
            generator.ResourceLimits = new() { MaximumMinorTicks = wanted - 1 };
            spread.ResourceLimits = new() { MaximumMinorTicks = between - 1 };
            var past = Count(generator.GetMinorTicks(majors, view)) == 0 && Count(spread.GetMinorTicks(majors, view)) == 0;
            var fallback = new LogDecadeMinorTickGenerator();
            PlotResourceLimits.Default = new() { MaximumMinorTicks = wanted };
            var held = Count(fallback.GetMinorTicks(majors, view)) == wanted;
            PlotResourceLimits.Default = new() { MaximumMinorTicks = wanted - 1 };
            return at && past && held && Count(fallback.GetMinorTicks(majors, view)) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an image of the chosen number of pixels is allowed and a larger one is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImagePixels_AreHeldToTheChosenLimit()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Side], Gen.Int[1, Side], Drawn.Of), static input =>
        {
            var (width, height) = input;
            var limits = new PlotResourceLimits { MaximumImagePixels = width * height };
            PlotResourceLimits.Default = new();
            using Image source = new(width, height, Colors.Black, limits);
            var file = source.GetImageBytes();
            var taller = height + 1;
            using var plot = new Plot { ResourceLimits = limits };
            var local = Draws(() => new Image(file, limits))
                && Draws(() => source.Resized(width, height))
                && Draws(() => plot.GetImage(width, height))
                && Draws(() => new Multiplot().Render(width, height, limits))
                && Refuses(() => new Image(width, taller, Colors.Black, limits))
                && Refuses(() => source.Resized(width, taller))
                && Refuses(() => plot.GetImage(width, taller))
                && Refuses(() => new Multiplot().Render(width, taller, limits))
                && Refuses(() => Drawing.CreateSurface(width, taller, limits))
                && Refuses(() => new Image(file, new PlotResourceLimits { MaximumImagePixels = Math.Max(1, (width * height) - 1) })) == (width * height > 1);
            PlotResourceLimits.Default = limits;
            return local && Draws(() => new Image(width, height)) && Draws(() => new Image(file))
                && Refuses(() => new Image(width, taller)) && Refuses(() => Drawing.CreateSurface(width, taller));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the typeface cache keeps to the chosen number, and shrinks when the number is lowered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Typefaces_ShrinkToTheChosenLimit()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Most], static most =>
        {
            PlotResourceLimits.Default = new() { MaximumCachedTypefaces = Most + most };
            var roomy = AsksFor(most + most, Most + most);
            PlotResourceLimits.Default = new() { MaximumCachedTypefaces = most };
            return roomy && AsksFor(most + 1, most);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a limit is positive, the largest number lifts it and no limits cannot be set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_ArePositive()
    {
        var checks = PropertyCheck.Holds(Gen.Int[int.MinValue, 0], static value =>
            Refuses(() => new PlotResourceLimits { MaximumHistogramBins = value })
            && Refuses(() => new PlotResourceLimits { MaximumContourLevels = value })
            && Refuses(() => new PlotResourceLimits { MaximumRangeValues = value })
            && Refuses(() => new PlotResourceLimits { MaximumMinorTicks = value })
            && Refuses(() => new PlotResourceLimits { MaximumImagePixels = value })
            && Refuses(() => new PlotResourceLimits { MaximumCachedTypefaces = value }));
        var lifted = new PlotResourceLimits { MaximumHistogramBins = int.MaxValue, MaximumRangeValues = int.MaxValue, MaximumImagePixels = int.MaxValue };

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => PlotResourceLimits.Default = null!).Throws<ArgumentNullException>();
        await Assert.That(Generate.Range(0, Most, 1, lifted)).Count().IsEqualTo(Most + 1);
        await Assert.That(Histogram.WithBinCount(Most, 0, 1, lifted).Counts).Count().IsEqualTo(Most);
        await Assert.That(() => Histogram.WithBinCount(int.MaxValue, 0, 1, lifted)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => Generate.Range(0, double.MaxValue, 1, lifted)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Gets whether a contour plot's levels are held to limits given to it.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="most">The most levels.</param>
    /// <returns>Whether an update past the limit is refused.</returns>
    private static bool ContourPlotHonours(PlotResourceLimits limits, int most)
    {
        Coordinates3d[] points = [new(0, 0, 0), new(1, 0, 1), new(0, 1, 0)];
        using var plot = new Plot();
        var contours = plot.Add.ContourLines(points);
        contours.ResourceLimits = limits;
        contours.ContourLineCount = most + most;
        return Refuses(() =>
        {
            contours.Update(points);
            return contours;
        });
    }

    /// <summary>Asks for typefaces and checks how many are remembered.</summary>
    /// <param name="names">How many names to ask for.</param>
    /// <param name="most">The most that may be remembered.</param>
    /// <returns>Whether the cache kept to the number.</returns>
    private static bool AsksFor(int names, int most)
    {
        var within = true;
        for (var index = 0; index < names; index++)
        {
            _ = Fonts.GetTypeface(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"limited font {index}"), false, false);
            within &= Fonts.CachedTypefaceCount <= most;
        }

        return within;
    }

    /// <summary>Counts items.</summary>
    /// <param name="items">The items.</param>
    /// <returns>How many there are.</returns>
    private static int Count(IEnumerable<double> items)
    {
        var count = 0;
        foreach (var _ in items)
        {
            count++;
        }

        return count;
    }
}
