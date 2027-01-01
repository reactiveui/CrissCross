// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Tests;
using CsCheck;
using TUnit.Core.Executors;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Property tests for <see cref="WinUiPlot"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class WinUiPlotPropertyTests
{
    /// <summary>The largest display scale tried.</summary>
    private const float LargestScale = 4;

    /// <summary>The furthest the pointer is from the corner of the control, along one side.</summary>
    private const float Furthest = 500;

    /// <summary>The most steps in one run.</summary>
    private const int MostSteps = 12;

    /// <summary>The step that shows a plot of the control's own making.</summary>
    private const int OwnPlot = 0;

    /// <summary>The step that shows a plot the caller made.</summary>
    private const int GivenPlot = 1;

    /// <summary>The step that shows the plot already shown.</summary>
    private const int SamePlot = 2;

    /// <summary>The step that gives the control a new set of plots.</summary>
    private const int NewMultiplot = 3;

    /// <summary>The step that turns the menu off.</summary>
    private const int MenuOff = 0;

    /// <summary>The step that gives the control a menu.</summary>
    private const int MenuGiven = 1;

    /// <summary>The step that asks for the menu to be shown.</summary>
    private const int MenuAsked = 2;

    /// <summary>The number of runs of a property that crosses threads.</summary>
    private const int ThreadRuns = 10;

    /// <summary>Checks any display scale and wheel setting are kept, and neither changes the scale a control outside a window detects.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayScaleAndHandleMouseWheelEvent_KeepWhatIsSetAndDetectDisplayScaleIsOneOutsideAWindow()
    {
        WinUiPlot control = new();
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Float[0, LargestScale], Gen.Bool, Drawn.Of), input =>
        {
            control.DisplayScale = input.First;
            control.HandleMouseWheelEvent = input.Second;
            return BitConverter.SingleToInt32Bits(control.DisplayScale) == BitConverter.SingleToInt32Bits(input.First)
                && control.HandleMouseWheelEvent == input.Second
                && control.DetectDisplayScale().CompareTo(1F) == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the control shows and owns whichever plot was given last, in any order of resets, with the same input processor and no graphics context throughout.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResetAndMultiplot_ShowAndOwnTheNewestPlot()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[OwnPlot, NewMultiplot].Array[0, MostSteps], static steps =>
        {
            WinUiPlot control = new();
            var processor = control.UserInputProcessor;
            foreach (var step in steps)
            {
                var before = control.Plot;
                var expected = ShowPlot(control, step);
                var isRight = (expected is null ? !ReferenceEquals(control.Plot, before) : ReferenceEquals(control.Plot, expected))
                    && ReferenceEquals(control.Plot.PlotControl, control)
                    && control.Multiplot.GetPlots() is [var shown] && ReferenceEquals(shown, control.Plot)
                    && ReferenceEquals(control.UserInputProcessor, processor)
                    && control.GRContext is null;
                if (!isRight)
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a request for the context menu reaches the menu the control has, at the place asked, and reaches nothing while the menu is off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuAndShowContextMenu_ReachTheMenuOnlyWhileThereIsOne()
    {
        var places = Gen.Float[0, Furthest];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[MenuOff, MenuAsked], places, places, Drawn.Of).Array[0, MostSteps], static steps =>
        {
            WinUiPlot control = new();
            RecordingMenu? menu = null;
            foreach (var (step, x, y) in steps)
            {
                if (step == MenuAsked)
                {
                    Pixel place = new(x, y);
                    var asked = menu?.Asked.Count ?? 0;
                    control.ShowContextMenu(place);
                    if (menu is not null && !(menu.Asked.Count == asked + 1 && menu.Asked[^1] == place))
                    {
                        return false;
                    }

                    continue;
                }

                menu = step == MenuGiven ? new() : null;
                control.Menu = menu;
                if (!ReferenceEquals(control.Menu, menu))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the control can be asked to redraw from its own thread and from any other, in any order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_IsAcceptedFromAnyThreadInAnyOrder()
    {
        List<bool[]> runs = [];
        Gen.Bool.Array[1, MostSteps].Sample(runs.Add, iter: ThreadRuns, threads: 1);
        WinUiPlot control = new();
        var refreshed = 0;
        foreach (var run in runs)
        {
            foreach (var isOnAnotherThread in run)
            {
                if (isOnAnotherThread)
                {
                    await Task.Run(control.Refresh);
                }
                else
                {
                    control.Refresh();
                }

                refreshed++;
            }
        }

        await Assert.That(refreshed).IsGreaterThan(0);
        await Assert.That(control.DispatcherQueue.HasThreadAccess).IsTrue();
    }

    /// <summary>Checks every plot cursor is shown, in any order, and a cursor that is not one of them is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetCursor_ShowsEveryPlotCursorInAnyOrder()
    {
        WinUiPlot control = new();
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Enum<PlotCursor>().Array[1, MostSteps], cursors =>
        {
            foreach (var cursor in cursors)
            {
                control.SetCursor(cursor);
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(() => control.SetCursor((PlotCursor)int.MaxValue)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Shows a plot on a control.</summary>
    /// <param name="control">The control.</param>
    /// <param name="step">Which plot to show.</param>
    /// <returns>The plot the control must now show, or <see langword="null"/> when the control made a new one itself.</returns>
    private static PlotModel? ShowPlot(WinUiPlot control, int step)
    {
        switch (step)
        {
            case OwnPlot:
            {
                control.Reset();
                return null;
            }

            case GivenPlot:
            {
                PlotModel given = new();
                control.Reset(given);
                return given;
            }

            case SamePlot:
            {
                var same = control.Plot;
                control.Reset(same);
                return same;
            }

            default:
            {
                var kept = control.Plot;
                control.Multiplot = new Multiplot(kept);
                return kept;
            }
        }
    }

    /// <summary>A menu that keeps each place it was asked to show itself at.</summary>
    private sealed class RecordingMenu : IPlotMenu
    {
        /// <summary>Gets the places the menu was asked to show itself at, oldest first.</summary>
        public List<Pixel> Asked { get; } = [];

        /// <inheritdoc/>
        public List<ContextMenuItem> ContextMenuItems { get; } = [];

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Reset() => Clear();

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Clear() => ContextMenuItems.Clear();

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Add(string label, Action<PlotModel> action) => ContextMenuItems.Add(new() { Label = label, OnInvoke = action });

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void AddSeparator() => ContextMenuItems.Add(new() { IsSeparator = true });

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void ShowContextMenu(Pixel pixel) => Asked.Add(pixel);
    }
}
