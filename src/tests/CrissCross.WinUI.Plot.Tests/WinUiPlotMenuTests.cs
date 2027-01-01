// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using CrissCross.Plot;
using Microsoft.UI.Xaml.Controls;
using TUnit.Core.Executors;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for <see cref="WinUiPlotMenu"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class WinUiPlotMenuTests
{
    /// <summary>The width and height a plot is drawn at before it is saved.</summary>
    private const int DrawnSize = 120;

    /// <summary>The number of items a new menu has.</summary>
    private const int DefaultItems = 4;

    /// <summary>The label of the item a test adds.</summary>
    private const string CustomLabel = "Count";

    /// <summary>The place of the copy item in a new menu.</summary>
    private const int CopyItem = 1;

    /// <summary>A display scale of two.</summary>
    private const float Double = 2F;

    /// <summary>The number of items of the menu the test fills: an action and a separator.</summary>
    private const int CustomItems = 2;

    /// <summary>An axis limit far from the data.</summary>
    private const double FarAway = 100;

    /// <summary>The error Windows gives when another program holds the clipboard open.</summary>
    private const int ClipboardCannotOpen = unchecked((int)0x800401D0);

    /// <summary>The position of the sample pointer.</summary>
    private static readonly Pixel Pointer = new(40F, 60F);

    /// <summary>Checks the save dialog is offered every picture format.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddFileTypes_OffersEachFormat()
    {
        Dictionary<string, IList<string>> choices = [];

        WinUiPlotMenu.AddFileTypes(choices);

        List<string> extensions = [];
        foreach (var choice in choices)
        {
            extensions.AddRange(choice.Value);
        }

        await Assert.That(string.Join(' ', extensions)).IsEqualTo(".png .jpg .jpeg .bmp .webp .svg");
    }

    /// <summary>Checks a new menu has the four standard items, and can be cleared, added to and reset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_CanBeClearedAddedAndReset()
    {
        WinUiPlot control = new();
        WinUiPlotMenu menu = new(control);
        var atFirst = menu.ContextMenuItems.Count;
        var invoked = 0;
        menu.Clear();
        menu.Add(CustomLabel, _ => invoked++);
        menu.AddSeparator();
        var flyout = menu.GetContextMenu(control.Plot);
        var custom = menu.ContextMenuItems.Count;
        menu.ContextMenuItems[0].OnInvoke(control.Plot);
        menu.Reset();

        await Assert.That(atFirst).IsEqualTo(DefaultItems);
        await Assert.That(custom).IsEqualTo(CustomItems);
        await Assert.That(flyout.Items[0]).IsTypeOf<MenuFlyoutItem>();
        await Assert.That(flyout.Items[1]).IsTypeOf<MenuFlyoutSeparator>();
        await Assert.That(((MenuFlyoutItem)flyout.Items[0]).Text).IsEqualTo(CustomLabel);
        await Assert.That(invoked).IsEqualTo(1);
        await Assert.That(menu.ContextMenuItems.Count).IsEqualTo(DefaultItems);
        await Assert.That(menu.DefaultSaveImageFilename).IsEqualTo("Plot.png");
    }

    /// <summary>Checks an item of the WinUI menu runs its action when it is chosen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChosenItem_RunsItsAction()
    {
        WinUiPlot control = new();
        WinUiPlotMenu menu = new(control);
        var chosen = 0;
        menu.Clear();
        menu.Add(CustomLabel, _ => chosen++);
        var item = (MenuFlyoutItem)menu.GetContextMenu(control.Plot).Items[0];

        new Microsoft.UI.Xaml.Automation.Peers.MenuFlyoutItemAutomationPeer(item).Invoke();

        await Assert.That(chosen).IsEqualTo(1);
    }

    /// <summary>Checks the copy item and the new window item do their work through the menu.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyAndNewWindowItems_DoTheirWork()
    {
        WinUiPlot control = new();
        string? launchedTitle = null;
        PlotModel? launchedPlot = null;
        WinUiPlotMenu menu = new(control, (plot, title) =>
        {
            launchedPlot = plot;
            launchedTitle = title;
            return OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        });
        control.Plot.RenderInMemory(DrawnSize, DrawnSize);

        menu.ContextMenuItems[CopyItem].OnInvoke(control.Plot);
        menu.OpenInNewWindow(control.Plot);

        await Assert.That(ReferenceEquals(launchedPlot, control.Plot)).IsTrue();
        await Assert.That(launchedTitle).IsEqualTo("Interactive Plot");
    }

    /// <summary>Checks a missing control or action is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingArguments_AreRefused()
    {
        WinUiPlotMenu menu = new(new());

        await Assert.That(static () => new WinUiPlotMenu(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => menu.Add("Nothing", null!)).Throws<ArgumentNullException>();
        await Assert.That(() => menu.Autoscale(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the menu is shown for the plot under the pointer, and not at all when it has no items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowContextMenu_NeedsAPlotAndItems()
    {
        WinUiPlot control = new();
        WinUiPlotMenu menu = new(control);
        PlotModel? withItems = null;
        PlotModel? withoutItems = null;
        await TestWindow.Show(control, () =>
        {
            control.Refresh();
            withItems = PlotMenuOperations.PlotForMenu(control, menu.ContextMenuItems.Count, Pointer);
            withoutItems = PlotMenuOperations.PlotForMenu(control, 0, Pointer);
            menu.ShowContextMenu(Pointer);
            menu.Clear();
            menu.ShowContextMenu(Pointer);
        });

        await Assert.That(withoutItems).IsNull();
        await Assert.That(withItems is null || ReferenceEquals(withItems, control.Plot)).IsTrue();
    }

    /// <summary>Checks a position in device pixels is divided by the display scale to place the menu.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToLayoutPoint_DividesByTheDisplayScale()
    {
        var point = WinUiPlotMenu.ToLayoutPoint(Pointer, Double);

        await Assert.That(point.X).IsEqualTo(Pointer.X / Double);
        await Assert.That(point.Y).IsEqualTo(Pointer.Y / Double);
    }

    /// <summary>Checks autoscale fits the axes to the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Autoscale_FitsTheAxesToTheData()
    {
        WinUiPlot control = new();
        WinUiPlotMenu menu = new(control);
        _ = control.Plot.Add.Scatter(1D, 1D);
        control.Plot.Axes.SetLimits(-FarAway, FarAway, -FarAway, FarAway);

        menu.Autoscale(control.Plot);
        var limits = control.Plot.Axes.GetLimits();

        await Assert.That(limits.Left).IsGreaterThan(-FarAway);
        await Assert.That(limits.Right).IsLessThan(FarAway);
    }

    /// <summary>Checks a drawn plot is saved, and that a plot not yet drawn, an unknown format or a path that cannot be written is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveImage_ReportsWhatWentWrong()
    {
        var folder = Directory.CreateTempSubdirectory("winui-plot-menu");
        try
        {
            var path = Path.Combine(folder.FullName, "plot.png");
            using PlotModel notDrawn = new();
            using PlotModel drawn = new();
            drawn.RenderInMemory(DrawnSize, DrawnSize);

            var notDrawnError = PlotMenuOperations.SaveImage(notDrawn, path);
            var formatError = PlotMenuOperations.SaveImage(drawn, Path.Combine(folder.FullName, "plot.unknown"));
            var folderError = PlotMenuOperations.SaveImage(drawn, Path.Combine(folder.FullName, "missing", "plot.png"));
            var saved = PlotMenuOperations.SaveImage(drawn, path);

            await Assert.That(notDrawnError).IsEqualTo(DrawnPlotSize.NotDrawnSaveError);
            await Assert.That(formatError).IsEqualTo("Unsupported image file format");
            await Assert.That(folderError).StartsWith("Image save failed: ");
            await Assert.That(saved).IsNull();
            await Assert.That(new FileInfo(path).Length).IsGreaterThan(0);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>Checks only the failures that saving a file can end in count as save failures.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSaveFailure_KnowsTheFailuresOfSaving()
    {
        await Assert.That(PlotMenuOperations.IsSaveFailure(new IOException())).IsTrue();
        await Assert.That(PlotMenuOperations.IsSaveFailure(new UnauthorizedAccessException())).IsTrue();
        await Assert.That(PlotMenuOperations.IsSaveFailure(new NotSupportedException())).IsTrue();
        await Assert.That(PlotMenuOperations.IsSaveFailure(new InvalidOperationException())).IsFalse();
    }

    /// <summary>Checks the image is saved where the user chose, and nothing is saved when the user cancels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveChosenImageAsync_SavesWhereTheUserChose()
    {
        var folder = Directory.CreateTempSubdirectory("winui-plot-menu");
        try
        {
            var path = Path.Combine(folder.FullName, "chosen.png");
            using PlotModel drawn = new();
            drawn.RenderInMemory(DrawnSize, DrawnSize);

            var cancelled = await WinUiPlotMenu.SaveChosenImageAsync(drawn, static () => Task.FromResult<string?>(null));
            var existsAfterCancel = File.Exists(path);
            var empty = await WinUiPlotMenu.SaveChosenImageAsync(drawn, static () => Task.FromResult<string?>(string.Empty));
            var saved = await WinUiPlotMenu.SaveChosenImageAsync(drawn, () => Task.FromResult<string?>(path));

            await Assert.That(cancelled).IsNull();
            await Assert.That(empty).IsNull();
            await Assert.That(existsAfterCancel).IsFalse();
            await Assert.That(saved).IsNull();
            await Assert.That(File.Exists(path)).IsTrue();
            await Assert.That(static () => WinUiPlotMenu.SaveChosenImageAsync(null!, static () => Task.FromResult<string?>(null))).Throws<ArgumentNullException>();
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>Checks a clipboard that another program holds is reported, not thrown, and other errors are thrown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryWriteClipboard_ReportsABusyClipboard()
    {
        var written = false;

        await Assert.That(WinUiPlotMenu.TryWriteClipboard(() => written = true)).IsTrue();
        await Assert.That(written).IsTrue();
        await Assert.That(WinUiPlotMenu.TryWriteClipboard(static () => throw Marshal.GetExceptionForHR(ClipboardCannotOpen)!)).IsFalse();
        await Assert.That(static () => WinUiPlotMenu.TryWriteClipboard(static () => throw new InvalidOperationException())).Throws<InvalidOperationException>();
    }

    /// <summary>Checks a drawn plot is copied as a picture, and a plot not yet drawn is not copied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyToClipboardAsync_CopiesADrawnPlot()
    {
        using PlotModel notDrawn = new();
        using PlotModel drawn = new();
        drawn.RenderInMemory(DrawnSize, DrawnSize);

        var package = await WinUiPlotMenu.CreatePicturePackageAsync(drawn.GetImageBytes(DrawnSize, DrawnSize));
        var copiedNotDrawn = await WinUiPlotMenu.CopyToClipboardAsync(notDrawn);
        _ = await WinUiPlotMenu.CopyToClipboardAsync(drawn);

        await Assert.That(copiedNotDrawn).IsFalse();
        await Assert.That(package.GetView().Contains(Windows.ApplicationModel.DataTransfer.StandardDataFormats.Bitmap)).IsTrue();
        await Assert.That(static () => WinUiPlotMenu.CopyToClipboardAsync(null!)).Throws<ArgumentNullException>();
    }
}
