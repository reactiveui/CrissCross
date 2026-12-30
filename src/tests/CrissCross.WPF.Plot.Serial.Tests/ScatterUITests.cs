// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks a scatter series.</summary>
public sealed class ScatterUITests
{
    /// <summary>The name of a line.</summary>
    private const string LineName = "Speed";

    /// <summary>A line color.</summary>
    private const string Red = "#FF0000";

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [10, 20, 30];

    /// <summary>Checks a series given a color by name can be seen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedSeriesColor_IsVisible()
    {
        using var host = new ChartHost();
        host.Model.InitializeLinesForScatterPoints(new(LineName, Xs, Ys, 0));
        var line = (ScatterUI)host.Model.PlotLinesCollectionUI[0];

        var alpha = line.PlotLine!.MarkerStyle.FillColor.A;

        await Assert.That(alpha).IsEqualTo(byte.MaxValue);
    }

    /// <summary>Checks the settings of a scatter series still change it after new data replaces its plot item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScatterSettings_ApplyAfterNewData()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var line = new ScatterUI(new(), data, Red);
        data.OnNext(new(LineName, Xs, Ys, 0));
        line.ChartSettings.Color = "#00FF00";
        line.ChartSettings.IsChecked = false;
        var hidden = new HiddenAndReplacedIsVisibleAndFillColor(line.PlotLine!.IsVisible, line.PlotLine.MarkerStyle.FillColor);
        data.OnNext(new(LineName, Xs, Ys, 0));

        var observed = new HiddenAndReplaced(hidden, new HiddenAndReplacedIsVisibleAndFillColor(line.PlotLine.IsVisible, line.PlotLine.MarkerStyle.FillColor));

        var expected = new HiddenAndReplacedIsVisibleAndFillColor(false, CrissCross.Plot.Color.FromHex("#00FF00"));
        await Assert.That(observed.Hidden).IsEqualTo(expected);
        await Assert.That(observed.Replaced).IsEqualTo(expected);
    }

    /// <summary>Checks too few Y values are refused and leave the series as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScatterWithTooFewValues_KeepsItsPoints()
    {
        using var line = new ScatterUI(new(), new PlotSeriesPoints(LineName, Xs, Ys, 0), Red);
        var before = line.PlotLine;
        var refused = false;
        try
        {
            line.InsertData(Xs, [1]);
        }
        catch (ArgumentOutOfRangeException)
        {
            refused = true;
        }

        var observed = new ScatterWithTooFewValuesKeepsItsPointsRefusedAndIsKept(refused, line.Plot.Plot.PlottableList.Contains(before!));

        await Assert.That(observed).IsEqualTo(new(true, true));
    }
}
