// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using TUnit.Core.Executors;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for <see cref="WinUiPlotViewer"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class WinUiPlotViewerTests
{
    /// <summary>The title of the sample window.</summary>
    private const string Title = "Viewer";

    /// <summary>The width of the sample window.</summary>
    private const int Width = 320;

    /// <summary>The height of the sample window.</summary>
    private const int Height = 240;

    /// <summary>Checks the window shows the plot in a control of its own, and gives the plot back when it closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Launch_ShowsThePlotAndGivesItBack()
    {
        WinUiPlot owner = new();
        var plot = owner.Plot;
        Window? shown = null;

        var window = WinUiPlotViewer.Launch(plot, Title, Width, Height, opened => shown = opened);
        var viewer = window.Content as WinUiPlot;
        var whileOpen = plot.PlotControl;
        var title = window.Title;
        window.Close();

        await Assert.That(ReferenceEquals(shown, window)).IsTrue();
        await Assert.That(title).IsEqualTo(Title);
        await Assert.That(viewer).IsNotNull();
        await Assert.That(ReferenceEquals(viewer!.Plot, plot)).IsTrue();
        await Assert.That(ReferenceEquals(whileOpen, viewer)).IsTrue();
        await Assert.That(ReferenceEquals(plot.PlotControl, owner)).IsTrue();
    }

    /// <summary>Checks each public form opens a window with the title it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Launch_OpensAWindowInEachForm()
    {
        var untitled = OpenedWindows.Track(WinUiPlotViewer.Launch(new WinUiPlot().Plot));
        var titled = OpenedWindows.Track(WinUiPlotViewer.Launch(new WinUiPlot().Plot, Title));
        var sized = OpenedWindows.Track(WinUiPlotViewer.Launch(new WinUiPlot().Plot, Title, Width, Height));

        await Assert.That(untitled.Title).IsEqualTo(string.Empty);
        await Assert.That(titled.Title).IsEqualTo(Title);
        await Assert.That(sized.Title).IsEqualTo(Title);
        await Assert.That(sized.Content).IsTypeOf<WinUiPlot>();
    }

    /// <summary>Checks a missing plot is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Launch_RefusesAMissingPlot() =>
        await Assert.That(static () => WinUiPlotViewer.Launch(null!)).Throws<ArgumentNullException>();
}
