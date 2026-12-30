// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the handling of the vertical axes of a chart.</summary>
public sealed partial class ChartAxesTests
{
    /// <summary>The color given to new axes.</summary>
    private const string Hex = "#102030";

    /// <summary>A label color.</summary>
    private const string LabelHex = "#405060";

    /// <summary>The second axis label.</summary>
    private const string SecondName = "Depth";

    /// <summary>The number of pairs of name and color.</summary>
    private const int Pairs = 2;

    /// <summary>Verifies that only a position in the list is accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThrowIfNotAnAxis_AcceptsOnlyPositions()
    {
        await Assert.That(static () => ChartAxes.ThrowIfNotAnAxis(0, 1)).ThrowsNothing();
        await Assert.That(static () => ChartAxes.ThrowIfNotAnAxis(-1, 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => ChartAxes.ThrowIfNotAnAxis(1, 1)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Verifies that an axis is shown and returned, and that a wrong position changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAxis_ShowsTheNamedAxisOnly()
    {
        using var plot = new PlotModel();
        var color = ColorNames.Resolve(Hex);
        List<IYAxis> axes = [ChartAxes.AddRightAxis(plot, in color), ChartAxes.AddRightAxis(plot, in color)];
        axes[0].IsVisible = false;
        axes[1].IsVisible = false;

        var shown = ChartAxes.ShowAxis(axes, 1);

        await Assert.That(ReferenceEquals(shown, axes[1])).IsTrue();
        await Assert.That(axes[0].IsVisible).IsFalse();
        await Assert.That(axes[1].IsVisible).IsTrue();
        await Assert.That(() => ChartAxes.ShowAxis(axes, axes.Count)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(axes[0].IsVisible).IsFalse();
    }

    /// <summary>Verifies that a new right axis is on the plot and drawn in the color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddRightAxis_DrawsTheAxisInTheColor()
    {
        using var plot = new PlotModel();
        var color = ColorNames.Resolve(Hex);

        var axis = ChartAxes.AddRightAxis(plot, in color);

        await Assert.That(plot.Axes.GetAxes()).Contains(axis);
        await Assert.That(axis.FrameLineStyle.Color).IsEqualTo(color);
        await Assert.That(axis.TickLabelStyle.ForeColor).IsEqualTo(color);
        await Assert.That(axis.MajorTickStyle.Color).IsEqualTo(color);
        await Assert.That(axis.MinorTickStyle.Color).IsEqualTo(color);
    }

    /// <summary>Verifies that the old axes are removed and one labeled axis is added for each pair of name and color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplaceRightAxes_KeepsTheShorterLength()
    {
        using var plot = new PlotModel();
        var color = ColorNames.Resolve(Hex);
        var old = ChartAxes.AddRightAxis(plot, in color);
        List<IYAxis> axes = [old];

        ChartAxes.ReplaceRightAxes(plot, axes, [FirstName, SecondName, FirstName], [LabelHex, Hex], in color);

        await Assert.That(plot.Axes.GetAxes()).DoesNotContain(old);
        await Assert.That(axes.Count).IsEqualTo(Pairs);
        await Assert.That(axes[0].Label.Text).IsEqualTo(FirstName);
        await Assert.That(axes[0].Label.ForeColor).IsEqualTo(ColorNames.Resolve(LabelHex));
        await Assert.That(axes[1].Label.Text).IsEqualTo(SecondName);
        await Assert.That(plot.Axes.GetAxes()).Contains(axes[1]);

        ChartAxes.ReplaceRightAxes(plot, axes, [FirstName], [], in color);

        await Assert.That(axes).IsEmpty();
    }
}
