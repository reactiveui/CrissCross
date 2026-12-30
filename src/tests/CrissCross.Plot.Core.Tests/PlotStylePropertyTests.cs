// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SharedTailContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PlotStyle</c>.</summary>
public sealed partial class PlotStylePropertyTests
{
    /// <summary>Checks a style read from a plot reads back after being applied to another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlotStyles_CopyBetweenPlots()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of), static input =>
        {
            var (red, green, blue) = input;
            using var source = new Plot();
            using var target = new Plot();
            source.FigureBackground.Color = new(red, green, blue);
            source.Add.Palette = new Palettes.Category20();
            var style = PlotStyle.FromPlot(source);
            style.Apply(target);
            var copied = PlotStyle.FromPlot(target);
            var difference = copied.WhereDifferentFrom(style);
            return style.Palette is Palettes.Category20 && ReferenceEquals(target.Add.Palette, style.Palette) && copied.FigureBackgroundColor == style.FigureBackgroundColor
                && difference.FigureBackgroundColor is null && difference.DataBackgroundColor is null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a plot without axes has no style to read, and styles differ only where they do.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlotStyles_NeedAnAxisAndCompare()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedTailContractCases.Most], static size =>
        {
            using var plot = new Plot();
            var first = PlotStyle.FromPlot(plot);
            var none = first.WhereDifferentFrom(first);
            Color odd = new((byte)size, (byte)size, (byte)size);
            var second = PlotStyle.FromPlot(plot);
            second.Palette = new Palettes.Category20();
            second.FigureBackgroundColor = odd;
            second.DataBackgroundColor = odd;
            second.AxisColor = odd;
            second.GridMajorLineColor = odd;
            second.LegendBackgroundColor = odd;
            second.LegendFontColor = odd;
            second.LegendOutlineColor = odd;
            var all = second.WhereDifferentFrom(first);

            plot.Axes.Remove(plot.Axes.Bottom);
            plot.Axes.Remove(plot.Axes.Left);
            plot.Axes.Remove(plot.Axes.Right);
            plot.Axes.Remove(plot.Axes.Title);
            foreach (var axis in AllAxes(plot))
            {
                plot.Axes.Remove(axis);
            }

            var refused = false;
            try
            {
                _ = PlotStyle.FromPlot(plot);
            }
            catch (InvalidOperationException)
            {
                refused = true;
            }

            return refused && none.AxisColor is null && none.Palette is null && odd.Equals(all.AxisColor!.Value);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks styles that set nothing differ only from styles that set something.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyStyles_DifferOnlyFromSetOnes()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedTailContractCases.Most], static size =>
        {
            using var plot = new Plot();
            var full = PlotStyle.FromPlot(plot);
            PlotStyle empty = new();
            var none = empty.WhereDifferentFrom(new PlotStyle());
            var fromEmpty = empty.WhereDifferentFrom(full);
            var fromFull = full.WhereDifferentFrom(empty);
            return size > 0 && none.AxisColor is null && fromEmpty.AxisColor is null && fromFull.AxisColor.Equals(full.AxisColor);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
