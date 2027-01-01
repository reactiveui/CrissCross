// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the plot control.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed partial class AvaPlotPropertyTests
{
    /// <summary>The number of random runs, each of which opens a window.</summary>
    private const int Iterations = 20;

    /// <summary>The smallest window side tried.</summary>
    private const int Smallest = 200;

    /// <summary>The largest window side tried.</summary>
    private const int Biggest = 600;

    /// <summary>A position inside every window tried, in both directions.</summary>
    private const double Inside = 100;

    /// <summary>Verifies a refreshed plot is rendered at its own size, and the wheel is consumed only when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DrawsAtTheSizeOfTheControlAndTheWheelIsHandledWhenAsked() =>
        await Assert.That(() => Gen.Select(Gen.Int[Smallest, Biggest], Gen.Int[Smallest, Biggest], Gen.Bool, Gen.Float[1, 2], Drawn.Of).Sample(
            static (width, height, handles, scale) =>
            {
                var plot = new AvaPlot { HandleMouseWheelEvent = handles, DisplayScale = scale };
                var window = new Window { Content = plot, Width = width, Height = height };
                bool? handled = null;
                window.AddHandler(InputElement.PointerWheelChangedEvent, (_, e) => handled = e.Handled, handledEventsToo: true);
                window.Show();
                plot.Refresh();
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                var size = plot.Plot.RenderManager.LastRender.FigureRect.Size;
                window.MouseWheel(new(Inside, Inside), new(0, 1));
                window.Close();
                return handled == handles
                    && plot.DisplayScale.CompareTo(scale) == 0
                    && plot.DetectDisplayScale().CompareTo(1F) == 0
                    && size.Width.CompareTo((float)width) == 0
                    && size.Height.CompareTo((float)height) == 0;
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();
}
