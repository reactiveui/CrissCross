// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using TUnit.Core.Executors;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Checks the rules of <see cref="WinUiPlotViewer"/> over generated input.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class WinUiPlotViewerPropertyTests
{
    /// <summary>The smallest side of a generated window.</summary>
    private const int SmallestSide = 100;

    /// <summary>The largest side of a generated window.</summary>
    private const int LargestSide = 800;

    /// <summary>The longest generated title.</summary>
    private const int LongestTitle = 24;

    /// <summary>The number of windows opened.</summary>
    private const int Iterations = 20;

    /// <summary>
    /// Checks that a window of any title and size shows the plot in a control of its own while it is open, and gives the plot
    /// back to its first control when it closes.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Launch_ShowsThePlotUnderAnyTitleAndGivesItBack()
    {
        var tried = 0;
        var side = Gen.Int[SmallestSide, LargestSide];

        Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, LongestTitle], side, side, static (title, width, height) => new Asked(title, width, height)).Sample(
            asked =>
            {
                tried++;
                WinUiPlot owner = new();
                var plot = owner.Plot;
                Window? shown = null;

                var window = WinUiPlotViewer.Launch(plot, asked.Title, asked.Width, asked.Height, opened => shown = opened);
                var whileOpen = ReferenceEquals(shown, window)
                    && window.Title == asked.Title
                    && window.Content is WinUiPlot viewer
                    && ReferenceEquals(viewer.Plot, plot)
                    && ReferenceEquals(plot.PlotControl, viewer);
                window.Close();

                return whileOpen && ReferenceEquals(plot.PlotControl, owner);
            },
            iter: Iterations,
            threads: 1);

        await Assert.That(tried).IsGreaterThanOrEqualTo(Iterations);
    }

    /// <summary>A window to ask for.</summary>
    /// <param name="Title">The title of the window.</param>
    /// <param name="Width">The width of the window.</param>
    /// <param name="Height">The height of the window.</param>
    private readonly record struct Asked(string Title, int Width, int Height);
}
