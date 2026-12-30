// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the plot viewer window over generated input.</summary>
public sealed class WpfPlotViewerPropertyTests
{
    /// <summary>The number of real windows that are opened.</summary>
    private const int WindowCases = 8;

    /// <summary>The documented default width.</summary>
    private const int DefaultWidth = 600;

    /// <summary>The documented default height.</summary>
    private const int DefaultHeight = 400;

    /// <summary>The smallest generated window side.</summary>
    private const int Smallest = 200;

    /// <summary>The largest generated window side.</summary>
    private const int Largest = 500;

    /// <summary>The last argument that a public overload is given.</summary>
    private enum Last
    {
        /// <summary>The plot.</summary>
        Plot = 0,

        /// <summary>The title.</summary>
        Title = 1,

        /// <summary>The width.</summary>
        Width = 2,

        /// <summary>The height.</summary>
        Height = 3,
    }

    /// <summary>Checks every overload shows the asked window, with defaults for what is left out, and gives the plot back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Viewer_GivesThePlotBack()
    {
        Gen.Select(Gen.Enum<Last>(), ChartGen.Name, Gen.Int[Smallest, Largest], Gen.Int[Smallest, Largest], Drawn.Of).Sample(
            static (last, title, width, height) =>
            {
                var control = new PlotControl();
                var shown = ModalWindows.CloseWhenShown(() => Launch(last, control.Plot, title, width, height));
                var expected = new ShownWindow(
                    last == Last.Plot ? string.Empty : title,
                    last < Last.Width ? DefaultWidth : width,
                    last < Last.Height ? DefaultHeight : height);
                return shown == expected && ReferenceEquals(control.Plot.PlotControl, control);
            },
            iter: WindowCases,
            threads: 1);
        await Task.CompletedTask;
    }

    /// <summary>Checks the plot goes back to its control when showing the window fails.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Launch_FailingWindow_GivesThePlotBack()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name, Gen.Int[Smallest, Largest], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (title, side, fails) = input;
                var control = new PlotControl();
                var seenTitle = string.Empty;
                var threw = false;
                try
                {
                    WpfPlotViewer.Launch(control.Plot, title, side, side, window =>
                    {
                        seenTitle = window.Title;
                        if (fails)
                        {
                            throw new InvalidOperationException(title);
                        }
                    });
                }
                catch (InvalidOperationException)
                {
                    threw = true;
                }

                return threw == fails && seenTitle == title && ReferenceEquals(control.Plot.PlotControl, control);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a plot shown alone gets an untitled window of the default size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Viewer_OfAPlotAlone_UsesTheDefaults()
    {
        var control = new PlotControl();

        var shown = ModalWindows.CloseWhenShown(() => WpfPlotViewer.Launch(control.Plot));

        ShownWindow expected = new(string.Empty, DefaultWidth, DefaultHeight);
        await Assert.That(shown).IsEqualTo(expected);
    }

    /// <summary>Checks a plot shown with a title gets a window of the default size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Viewer_OfATitledPlot_UsesTheDefaultSize()
    {
        var control = new PlotControl();

        var shown = ModalWindows.CloseWhenShown(() => WpfPlotViewer.Launch(control.Plot, nameof(Last.Title)));

        ShownWindow expected = new(nameof(Last.Title), DefaultWidth, DefaultHeight);
        await Assert.That(shown).IsEqualTo(expected);
    }

    /// <summary>Checks a plot shown with a width gets a window of the default height.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Viewer_OfAPlotWithAWidth_UsesTheDefaultHeight()
    {
        var control = new PlotControl();

        var shown = ModalWindows.CloseWhenShown(() => WpfPlotViewer.Launch(control.Plot, nameof(Last.Width), Smallest));

        ShownWindow expected = new(nameof(Last.Width), Smallest, DefaultHeight);
        await Assert.That(shown).IsEqualTo(expected);
    }

    /// <summary>Calls one of the public overloads.</summary>
    /// <param name="last">The last argument to give.</param>
    /// <param name="plot">The plot.</param>
    /// <param name="title">The title.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    private static void Launch(Last last, CrissCross.Plot.Plot plot, string title, int width, int height)
    {
        switch (last)
        {
            case Last.Plot:
            {
                WpfPlotViewer.Launch(plot);
                break;
            }

            case Last.Title:
            {
                WpfPlotViewer.Launch(plot, title);
                break;
            }

            case Last.Width:
            {
                WpfPlotViewer.Launch(plot, title, width);
                break;
            }

            default:
            {
                WpfPlotViewer.Launch(plot, title, width, height);
                break;
            }
        }
    }
}
