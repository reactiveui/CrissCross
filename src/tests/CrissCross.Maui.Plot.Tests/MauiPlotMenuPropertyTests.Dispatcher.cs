// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Maui.Controls;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="MauiPlotMenu"/>.</summary>
public sealed partial class MauiPlotMenuPropertyTests
{
    /// <summary>The title of a failed save.</summary>
    private const string Failure = "Error";

    /// <summary>The name of a saved picture.</summary>
    private const string ChartFile = "chart.png";

    /// <summary>The number of default items.</summary>
    private const int DefaultItems = 5;

    /// <summary>The largest number of added items.</summary>
    private const int Added = 4;

    /// <summary>Checks any items that are added show in the flyout in order, and invoke their action.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_AreShownInOrder() =>
        await Assert.That(() => Gen.Select(Gen.Bool.Array[0, Added], Gen.Bool, Gen.Int[0, PlotGenerators.Size], Gen.Int[0, PlotGenerators.Size], Drawn.Of).Sample(
            static (separators, isCleared, x, y) =>
            {
                using var plot = new PlotControl();
                PlotGenerators.Draw(plot);
                var menu = new MauiPlotMenu(plot);
                var isDefault = menu.ContextMenuItems.Count == DefaultItems && menu.GetDefaultContextMenuItems().Length == DefaultItems;
                if (isCleared)
                {
                    menu.Clear();
                }

                var invoked = 0;
                foreach (var isSeparator in separators)
                {
                    if (isSeparator)
                    {
                        menu.AddSeparator();
                    }
                    else
                    {
                        menu.Add("Mine", _ => invoked++);
                    }
                }

                var count = menu.ContextMenuItems.Count;
                var flyout = menu.GetContextMenu(plot.Plot);
                foreach (var item in menu.ContextMenuItems)
                {
                    if (item is { IsSeparator: false, Label: "Mine" })
                    {
                        item.OnInvoke(plot.Plot);
                    }
                }

                menu.ShowContextMenu(new(x, y));
                menu.Clear();
                menu.ShowContextMenu(new(x, y));
                menu.Reset();
                var mine = Array.FindAll(separators, static value => !value).Length;
                return isDefault && flyout.Count == count && invoked == mine
                    && count == separators.Length + (isCleared ? 0 : DefaultItems)
                    && menu.ContextMenuItems.Count == DefaultItems;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the zoom actions change the visible range, and scaling fits the data again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ZoomAndAutoscale_ChangeTheRange() =>
        await Assert.That(static () => PlotGenerators.Points.Sample(
            static points =>
            {
                using var plot = new PlotControl();
                _ = plot.Plot.Add.Scatter(PlotGenerators.XsOf(points), PlotGenerators.YsOf(points));
                var menu = new MauiPlotMenu(plot, TimeProvider.System);
                menu.Autoscale(plot.Plot);
                var axis = plot.Plot.Axes.Bottom;
                var span = axis.Max - axis.Min;
                menu.ZoomIn(plot.Plot);
                var zoomedIn = axis.Max - axis.Min;
                menu.Autoscale(plot.Plot);
                menu.ZoomOut(plot.Plot);
                return zoomedIn < span && axis.Max - axis.Min > span;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a refused name writes nothing and gives the reason.</summary>
    /// <param name="typed">The name the user typed.</param>
    /// <param name="reason">The reason shown to the user.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("NUL", "Windows reserves the name 'NUL' for a device. Choose another name.")]
    [Arguments("a:b", "A file name cannot contain ':'.")]
    [Arguments("folder/chart", "A file name cannot contain '/'.")]
    [Arguments("a\tb", "A file name cannot contain control characters.")]
    public async Task SaveRequestedImage_RefusesTheName(string typed, string reason)
    {
        var folder = Directory.CreateTempSubdirectory("maui-plot-");
        try
        {
            using var plot = new PlotControl();
            PlotGenerators.Draw(plot);
            var observed = MauiPlotMenu.SaveRequestedImage(plot.Plot, folder.FullName, typed, "Plot", ".png");

            await Assert.That(observed).IsEqualTo(new(Failure, reason));
            await Assert.That(folder.GetFileSystemInfos()).IsEmpty();
        }
        finally
        {
            folder.Delete(true);
        }
    }

    /// <summary>Checks an accepted name is saved in the folder with the chosen extension.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveRequestedImage_SavesAnAcceptedName()
    {
        var folder = Directory.CreateTempSubdirectory("maui-plot-");
        try
        {
            using var plot = new PlotControl();
            PlotGenerators.Draw(plot);
            var observed = MauiPlotMenu.SaveRequestedImage(plot.Plot, folder.FullName, DottedName, "Plot", ".png");

            var path = Path.Combine(folder.FullName, $"{DottedName}.png");
            await Assert.That(observed).IsEqualTo(new("Success", $"Image saved to {path}"));
            await Assert.That(File.Exists(path)).IsTrue();
        }
        finally
        {
            folder.Delete(true);
        }
    }

    /// <summary>Checks a picture is saved, and a folder that cannot be made is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveImage_ReportsTheResult()
    {
        using var plot = new PlotControl();
        PlotGenerators.Draw(plot);
        var folder = Directory.CreateTempSubdirectory().FullName;
        try
        {
            var saved = MauiPlotMenu.SaveImage(plot.Plot, folder, ChartFile);
            var failed = MauiPlotMenu.SaveImage(plot.Plot, Path.Combine(folder, ChartFile), "other.png");
            var observed = new TitleAndFailed(saved.Title, failed.Title);

            await Assert.That(observed.Title).IsEqualTo("Success");
            await Assert.That(observed.Failed).IsEqualTo(Failure);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    /// <summary>Checks saving a plot that was never drawn says why it cannot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveImage_NeverDrawnPlot_SaysWhy()
    {
        using var plot = new PlotControl();
        var folder = Directory.CreateTempSubdirectory().FullName;
        try
        {
            var observed = MauiPlotMenu.SaveImage(plot.Plot, folder, ChartFile);

            await Assert.That(observed.Title).IsEqualTo(Failure);
            await Assert.That(observed.Message).IsEqualTo("Image save failed: the plot has not been drawn yet");
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }
}
