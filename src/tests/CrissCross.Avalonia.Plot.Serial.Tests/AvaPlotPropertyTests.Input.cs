// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
using AvaKey = Avalonia.Input.Key;
using PlotCursor = CrissCross.Plot.Cursor;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Checks how the plot control translates input, and the parts of it a window does not reach.</summary>
public sealed partial class AvaPlotPropertyTests
{
    /// <summary>The size of the drawn window.</summary>
    private const int Size = 200;

    /// <summary>The middle of the drawn window.</summary>
    private const float Middle = 100;

    /// <summary>Verifies every plot cursor has an Avalonia cursor, and an unknown one is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task SetCursor_AcceptsEveryPlotCursor()
    {
        var unknown = Observe();

        static bool Observe()
        {
            var plot = new AvaPlot();
            foreach (var cursor in Enum.GetValues<PlotCursor>())
            {
                plot.Cursor = null;
                plot.SetCursor(cursor);
                if (plot.Cursor is null)
                {
                    throw new InvalidOperationException(cursor.ToString());
                }
            }

            try
            {
                plot.SetCursor((PlotCursor)int.MaxValue);
                return false;
            }
            catch (ArgumentOutOfRangeException)
            {
                return true;
            }
        }

        await Assert.That(unknown).IsTrue();
    }

    /// <summary>Verifies any button, wheel direction and modifier set leaves the modifiers the processor holds matching the event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task PointerActions_KeepTheModifiersOfTheLastEvent()
    {
        var processor = new AvaPlot().UserInputProcessor;
        var buttons = Gen.Enum<PointerUpdateKind>();
        var modifiers = Gen.Int[0, (int)(KeyModifiers.Alt | KeyModifiers.Control | KeyModifiers.Shift)].Select(static v => (KeyModifiers)v);
        Gen.Select(buttons, buttons, modifiers, Gen.Int[-1, 1], Drawn.Of).Sample(
            (down, up, mods, wheel) =>
            {
                processor.ProcessMouseDown(new(1, 1), down, mods);
                processor.ProcessMouseUp(new(1, 1), up, mods);
                processor.ProcessMouseMove(new(Middle, Middle), mods);
                processor.ProcessMouseWheel(new(Middle, Middle), wheel, mods);
                return QueuedWork.Run(processor.KeyState.IsPressed(StandardKeys.Alt) == ((mods & KeyModifiers.Alt) != 0)
                    && processor.KeyState.IsPressed(StandardKeys.Control) == ((mods & KeyModifiers.Control) != 0)
                    && processor.KeyState.IsPressed(StandardKeys.Shift) == ((mods & KeyModifiers.Shift) != 0));
            },
            threads: 1);
    }

    /// <summary>Verifies keys typed into the window reach the plot while they are held.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Keyboard_ReachesThePlot()
    {
        var plot = new AvaPlot();
        var window = new Window { Content = plot, Width = Size, Height = Size };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        _ = plot.Focus();
        window.KeyPress(AvaKey.LeftShift, RawInputModifiers.None, PhysicalKey.ShiftLeft, null);
        var held = plot.UserInputProcessor.KeyState.IsPressed(StandardKeys.Shift);
        window.KeyRelease(AvaKey.LeftShift, RawInputModifiers.None, PhysicalKey.ShiftLeft, null);
        var released = !plot.UserInputProcessor.KeyState.IsPressed(StandardKeys.Shift);
        window.Close();

        await Assert.That(held && released).IsTrue();
    }

    /// <summary>Verifies the control's small parts: no GPU context, resetting to the same plot, drawing without Skia and a turned off menu.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Control_HandlesItsEdges()
    {
        var plot = new AvaPlot();
        var current = plot.Plot;
        plot.Reset(current);
        using var first = new AvaPlot.CustomDrawOp(new Rect(0, 0, Size, Size), plot.Multiplot);
        using var second = new AvaPlot.CustomDrawOp(new Rect(0, 0, Size, Size), plot.Multiplot);
        AvaPlot.Draw(null, plot.Multiplot, first.Bounds);
        var equality = first.Equals(first) && !first.Equals(second) && first.GetHashCode() == first.GetHashCode();
        plot.Menu = null;
        plot.ShowContextMenu(default);
        var observed = new ControlHandlesItsEdgesObservation(ReferenceEquals(plot.Plot, current), plot.GRContext is null, equality, plot.Menu is null, first.HitTest(default));

        await Assert.That(observed).IsEqualTo(new(true, true, true, true, true));
    }

    /// <summary>Verifies a menu opens only where there is a plot and something to show, and saves only to a path it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Menu_OpensAndSavesOnlyWhenItCan()
    {
        var folder = Directory.CreateTempSubdirectory("crisscross-plot");
        try
        {
            var path = Path.Combine(folder.FullName, "plot.png");
            var unwritable = Path.Combine(folder.FullName, "missing", "plot.png");
            var plot = new AvaPlot();
            var window = new Window { Content = plot, Width = Size, Height = Size };
            window.Show();
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            var menu = (AvaPlotMenu)plot.Menu!;
            var middle = new Pixel(Middle, Middle);
            menu.ShowContextMenu(middle);
            menu.OpenSaveImageDialog(plot.Plot);
            Dispatcher.UIThread.RunJobs();
            AvaPlotMenu.SaveImage(plot.Plot, null);
            AvaPlotMenu.SaveImage(plot.Plot, " ");
            AvaPlotMenu.SaveImage(plot.Plot, unwritable);
            AvaPlotMenu.SaveImage(plot.Plot, path);
            menu.Clear();
            menu.ShowContextMenu(middle);
            window.Close();

            await Assert.That(File.Exists(path)).IsTrue();
            await Assert.That(File.Exists(unwritable)).IsFalse();
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
