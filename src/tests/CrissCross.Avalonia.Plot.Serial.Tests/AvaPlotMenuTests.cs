// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.Plot;
#else
using CrissCross.Avalonia.Plot;
#endif
using CrissCross.Plot;
using SkiaSharp;
using PlotColor = CrissCross.Plot.Color;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Checks a plot's right-click menu, and how it takes mouse and keyboard input.</summary>
public sealed class AvaPlotMenuTests
{
    /// <summary>The width of the window.</summary>
    private const int Width = 320;

    /// <summary>The height of the window.</summary>
    private const int Height = 240;

    /// <summary>How far a drag moves.</summary>
    private const int DragDistance = 80;

    /// <summary>The middle of the window.</summary>
    private static readonly Point Middle = new Rect(0, 0, Width, Height).Center;

    /// <summary>Checks the menu can be changed, and each item runs its action with the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Menu_RunsTheChosenAction()
    {
        var plot = new AvaPlot();
        var menu = (AvaPlotMenu)plot.Menu!;
        var defaults = menu.ContextMenuItems.Count;
        List<object?> received = [];
        menu.Clear();
        menu.AddSeparator();
        menu.Add("Export", received.Add);
        var items = (List<MenuItem>)menu.GetContextMenu(plot.Plot).ItemsSource!;
        items[1].RaiseEvent(new(MenuItem.ClickEvent));
        menu.Reset();
        var observed = new MenuRunsTheChosenActionObservation(defaults, items[0].Header, items[1].Header, ReferenceEquals(received[0], plot.Plot), menu.ContextMenuItems.Count);

        await Assert.That(observed.Separator).IsEqualTo("-");
        await Assert.That(observed.Header).IsEqualTo("Export");
        await Assert.That(observed.GotPlot).IsTrue();
        await Assert.That(observed.AfterReset).IsEqualTo(observed.Defaults);
    }

    /// <summary>Checks copying puts a picture of the plot on the clipboard, the right way up and in the right colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartDispatcherTestExecutor>]
    public async Task CopyToClipboard_CopiesThePicture()
    {
        var plot = new AvaPlot();
        plot.Plot.FigureBackground.Color = PlotColor.FromHex("#0A141E");
        var window = new Window { Content = plot, Width = Width, Height = Height };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            ((AvaPlotMenu)plot.Menu!).CopyToClipboard(plot.Plot);
            Dispatcher.UIThread.RunJobs();
            using var copied = await window.Clipboard!.TryGetBitmapAsync();
            await using MemoryStream stream = new();
            copied!.Save(stream, new PngBitmapEncoderOptions());
            using var decoded = SKBitmap.Decode(stream.ToArray());
            var color = decoded.GetPixel(0, 0);
            var picture = new WidthHeightAndColor(decoded.Width, decoded.Height, color.ToString());

            await Assert.That(picture.Width).IsEqualTo(Width);
            await Assert.That(picture.Height).IsEqualTo(Height);
            await Assert.That(picture.Color).IsEqualTo("#ff0a141e");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks copying a plot that was never drawn leaves the clipboard as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartDispatcherTestExecutor>]
    public async Task CopyToClipboard_NeverDrawnPlot_DoesNothing()
    {
        const string Kept = "kept";

        var plot = new AvaPlot();
        var window = new Window { Content = plot, Width = Width, Height = Height };
        window.Show();
        try
        {
            await window.Clipboard!.SetTextAsync(Kept);
            ((AvaPlotMenu)plot.Menu!).CopyToClipboard(new());
            var text = await window.Clipboard!.TryGetTextAsync();

            await Assert.That(text).IsEqualTo(Kept);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the save dialog starts with the given name and offers each picture format.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateSaveOptions_OffersEachFormat()
    {
        var options = AvaPlotMenu.CreateSaveOptions("chart.png");

        List<string> patterns = [];
        foreach (var type in options.FileTypeChoices!)
        {
            patterns.AddRange(type.Patterns!);
        }

        await Assert.That(options.SuggestedFileName).IsEqualTo("chart.png");
        await Assert.That(string.Join(' ', patterns)).IsEqualTo("*.png *.jpg *.jpeg *.bmp *.webp *.svg *");
    }

    /// <summary>Checks a clipboard that another program holds is reported, and other faults are not hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryWriteClipboard_ReportsARefusalOnly()
    {
        var held = await AvaPlotMenu.TryWriteClipboardAsync(static () => Task.FromException(new TimeoutException()));
        var written = await AvaPlotMenu.TryWriteClipboardAsync(static () => Task.CompletedTask);
        var refused = await AvaPlotMenu.TryWriteClipboardAsync(static () => Task.FromException(new System.ComponentModel.Win32Exception()));

        await Assert.That(refused).IsFalse();
        await Assert.That(held).IsFalse();
        await Assert.That(written).IsTrue();
        await Assert.That(static () => AvaPlotMenu.TryWriteClipboardAsync(static () => Task.FromException(new InvalidOperationException())))
            .Throws<InvalidOperationException>();
    }

    /// <summary>Checks a fault of the copy reaches the application's error handling on the UI thread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task RaiseFault_ReachesTheUiThreadHandler()
    {
        var fault = new InvalidOperationException("copy");

        Exception? seen = null;
        DispatcherUnhandledExceptionEventHandler handler = (_, args) =>
        {
            seen = args.Exception;
            args.Handled = true;
        };
        Dispatcher.UIThread.UnhandledException += handler;
        try
        {
            AvaPlotMenu.RaiseFault(Task.FromException(fault));
            Dispatcher.UIThread.RunJobs();

            await Assert.That(seen).IsSameReferenceAs(fault);
        }
        finally
        {
            Dispatcher.UIThread.UnhandledException -= handler;
        }
    }

    /// <summary>Checks a plot without a window has nowhere to save or copy to, and does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task PlotWithoutAWindow_HasNothingToOpen() =>
        await Assert.That(static () =>
        {
            var plot = new AvaPlot();
            foreach (var item in plot.Menu!.ContextMenuItems)
            {
                item.OnInvoke(plot.Plot);
            }
        }).ThrowsNothing();

    /// <summary>Checks a plot that was drawn but has no window has no clipboard to copy to, and does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task DrawnPlotWithoutAWindow_HasNoClipboard() =>
        await Assert.That(static () =>
        {
            const int Side = 100;
            var plot = new AvaPlot();
            _ = plot.Plot.GetImage(Side, Side);
            new AvaPlotMenu(plot).CopyToClipboard(plot.Plot);
        }).ThrowsNothing();

    /// <summary>Checks a right click opens the menu, and a plot can turn its menu off.</summary>
    /// <param name="hasMenu">Whether the plot has a menu.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task RightClick_OpensTheMenu(bool hasMenu)
    {
        var plot = new AvaPlot();
        var menu = new RecordingMenu();
        plot.Menu = hasMenu ? menu : null;
        var window = new Window { Content = plot, Width = Width, Height = Height };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        window.MouseDown(Middle, MouseButton.Right);
        window.MouseUp(Middle, MouseButton.Right);
        window.Close();

        await Assert.That(menu.Shown).IsEqualTo(hasMenu ? 1 : 0);
    }

    /// <summary>Checks the wheel zooms the plot, a drag moves it, and the autoscale key puts it back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Input_MovesThePlot()
    {
        var plot = new AvaPlot();
        _ = plot.Plot.Add.Line(0, 0, 1, 1);
        var window = new Window { Content = plot, Width = Width, Height = Height };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        var first = plot.Plot.Axes.GetLimits();
        window.MouseWheel(Middle, new(0, 1));
        var second = plot.Plot.Axes.GetLimits();
        window.MouseDown(Middle, MouseButton.Left);
        window.MouseMove(Middle.WithX(Middle.X + DragDistance));
        window.MouseUp(Middle.WithX(Middle.X + DragDistance), MouseButton.Left);
        var third = plot.Plot.Axes.GetLimits();
        window.MouseDown(Middle, MouseButton.Middle);
        window.MouseUp(Middle, MouseButton.Middle);
        var fourth = plot.Plot.Axes.GetLimits();
        window.Close();
        var limits = new InputMovesThePlotObservation(first, second, third, fourth);

        await Assert.That(limits.Zoomed.HorizontalSpan).IsLessThan(limits.Start.HorizontalSpan);
        await Assert.That(limits.Dragged.Left).IsLessThan(limits.Zoomed.Left);
        await Assert.That(limits.Reset.Left).IsEqualTo(limits.Start.Left);
    }

    /// <summary>Counts how often a menu is shown.</summary>
    private sealed class RecordingMenu : IPlotMenu
    {
        /// <inheritdoc/>
        public List<ContextMenuItem> ContextMenuItems { get; set; } = [];

        /// <summary>Gets how often the menu was shown.</summary>
        internal int Shown { get; private set; }

        /// <inheritdoc/>
        public void ShowContextMenu(Pixel pixel) => Shown++;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Reset() => Clear();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear() => ContextMenuItems.Clear();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(string label, Action<CrissCross.Plot.Plot> action) => ContextMenuItems.Add(new() { Label = label, OnInvoke = action });

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddSeparator() => ContextMenuItems.Add(new() { IsSeparator = true });
    }
}
