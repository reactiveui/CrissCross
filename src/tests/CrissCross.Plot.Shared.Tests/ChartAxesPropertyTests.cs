// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Properties of the handling of the vertical axes of a chart, each against a plain model.</summary>
public sealed class ChartAxesPropertyTests
{
    /// <summary>The largest number of axes tried.</summary>
    private const int MostAxes = 5;

    /// <summary>The color of new axes.</summary>
    private const string Black = "Black";

    /// <summary>Verifies that exactly the positions of a list are accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThrowIfNotAnAxis_RefusesEverythingOutsideTheList()
    {
        Gen.Select(Gen.Int[-MostAxes, MostAxes + MostAxes], Gen.Int[0, MostAxes], Drawn.Of).Sample(static (axis, count) =>
        {
            var inside = false;
            for (var i = 0; i < count; i++)
            {
                inside |= i == axis;
            }

            var refused = false;
            try
            {
                ChartAxes.ThrowIfNotAnAxis(axis, count);
            }
            catch (ArgumentOutOfRangeException)
            {
                refused = true;
            }

            return refused != inside;
        });
        await Assert.That(static () => ChartAxes.ThrowIfNotAnAxis(int.MinValue, int.MaxValue)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Verifies that showing an axis leaves the visibility of the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAxis_KeepsTheOtherAxesAsTheyWere()
    {
        var cases = Gen.Bool.Array[1, MostAxes].SelectMany(static shown => Gen.Int[0, shown.Length - 1].Select(axis => new ShownAndAxis(shown, axis)));

        cases.Sample(static item =>
        {
            using var plot = new PlotModel();
            var black = ColorNames.Resolve(Black);
            var axes = new List<IYAxis>();
            foreach (var visible in item.Shown)
            {
                var added = ChartAxes.AddRightAxis(plot, in black);
                added.IsVisible = visible;
                axes.Add(added);
            }

            var same = ReferenceEquals(ChartAxes.ShowAxis(axes, item.Axis), axes[item.Axis]);
            for (var i = 0; i < axes.Count; i++)
            {
                same &= axes[i].IsVisible == (item.Shown[i] || i == item.Axis);
            }

            return same;
        });
        await Assert.That(static () => ChartAxes.ShowAxis([], 0)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Verifies that replacing axes leaves one axis for each name that has a color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplaceRightAxes_PairsNamesWithColors()
    {
        var names = Gen.String[Gen.Char.AlphaNumeric, 1, MostAxes].Array[0, MostAxes];
        var colors = Gen.OneOf("#000000", "#ff0000", "Blue").Array[0, MostAxes];

        Gen.Select(names, colors, Gen.Int[0, MostAxes], Drawn.Of).Sample(static (names, colors, previous) =>
        {
            using var plot = new PlotModel();
            var black = ColorNames.Resolve(Black);
            var others = CountAxes(plot);
            var axes = new List<IYAxis>();
            for (var i = 0; i < previous; i++)
            {
                axes.Add(ChartAxes.AddRightAxis(plot, in black));
            }

            ChartAxes.ReplaceRightAxes(plot, axes, names, colors, in black);

            var expected = Math.Min(names.Length, colors.Length);
            var same = axes.Count == expected && CountAxes(plot) == others + expected;
            for (var i = 0; same && i < expected; i++)
            {
                same = axes[i].Label.Text == names[i] && axes[i].Label.ForeColor.Equals(ColorNames.Resolve(colors[i]));
            }

            return same;
        });
        await Assert.That(names).IsNotNull();
    }

    /// <summary>Counts the axes of a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The number of axes.</returns>
    private static int CountAxes(PlotModel plot)
    {
        var count = 0;
        foreach (var axis in plot.Axes.GetAxes())
        {
            count += axis is null ? 0 : 1;
        }

        return count;
    }
}
