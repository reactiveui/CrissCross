// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using CrissCross.Plot;
using CrissCross.Plot.IO;
using AvaPixelFormat = Avalonia.Platform.PixelFormat;
using PlotImage = CrissCross.Plot.Image;
using PlotModel = CrissCross.Plot.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Provides context-menu actions for the Avalonia plot control.</summary>
[System.Diagnostics.DebuggerDisplay("AvaPlotMenu: {DefaultSaveImageFilename}")]
public class AvaPlotMenu : IPlotMenu
{
    /// <summary>The number of color bytes in each image pixel.</summary>
    private const int BytesPerPixel = 4;

    /// <summary>Image file types supported by the save dialog.</summary>
    private static readonly FilePickerFileType[] FilePickerFileTypes =
    [
        new("PNG Files") { Patterns = ["*.png"] },
        new("JPEG Files") { Patterns = ["*.jpg", "*.jpeg"] },
        new("BMP Files") { Patterns = ["*.bmp"] },
        new("WebP Files") { Patterns = ["*.webp"] },
        new("SVG Files") { Patterns = ["*.svg"] },
        new("All Files") { Patterns = ["*"] },
    ];

    /// <summary>The plot control that owns this menu.</summary>
    private readonly AvaPlot _control;

    /// <summary>Initializes a new instance of the <see cref="AvaPlotMenu"/> class.</summary>
    /// <param name="avaPlot">The control that owns the menu.</param>
    public AvaPlotMenu(AvaPlot avaPlot)
    {
        ArgumentExceptionHelper.ThrowIfNull(avaPlot);
        _control = avaPlot;
        Reset();
    }

    /// <summary>Gets or sets the default image file name.</summary>
    public string DefaultSaveImageFilename { get; set; } = "Plot.png";

    /// <inheritdoc/>
    public List<ContextMenuItem> ContextMenuItems { get; set; } = [];

    /// <summary>Creates the default context-menu items.</summary>
    /// <returns>The default menu items.</returns>
    public ContextMenuItem[] GetDefaultContextMenuItems()
    {
        ContextMenuItem saveImage = new() { Label = "Save Image", OnInvoke = OpenSaveImageDialog };
        ContextMenuItem copyImage = new() { Label = "Copy to Clipboard", OnInvoke = CopyToClipboard };
        ContextMenuItem autoscale = new() { Label = "Autoscale", OnInvoke = Autoscale };
        return [saveImage, copyImage, autoscale];
    }

    /// <summary>Creates a context menu for a plot.</summary>
    /// <param name="plot">The plot for menu actions.</param>
    /// <returns>The Avalonia context menu.</returns>
    public ContextMenu GetContextMenu(PlotModel plot)
    {
        List<MenuItem> items = [];
        foreach (var contextMenuItem in ContextMenuItems)
        {
            if (contextMenuItem.IsSeparator)
            {
                items.Add(new() { Header = "-" });
                continue;
            }

            MenuItem menuItem = new() { Header = contextMenuItem.Label };
            menuItem.Click += (_, _) => contextMenuItem.OnInvoke(plot);
            items.Add(menuItem);
        }

        return new() { ItemsSource = items };
    }

    /// <summary>Opens the save dialog for the plot image.</summary>
    /// <param name="plot">The plot to save.</param>
    public void OpenSaveImageDialog(PlotModel plot) => _ = OpenSaveImageDialogAsync(plot);

    /// <summary>Copies the plot image to the system clipboard.</summary>
    /// <param name="plot">The plot to copy.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyToClipboard(PlotModel plot) => RaiseFault(WriteToClipboardAsync(plot));

    /// <summary>Autoscales the plot and refreshes the control.</summary>
    /// <param name="plot">The plot to autoscale.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Autoscale(PlotModel plot) => PlotMenuOperations.Autoscale(_control, plot);

    /// <inheritdoc/>
    public void ShowContextMenu(Pixel pixel)
    {
        if (PlotMenuOperations.PlotForMenu(_control, ContextMenuItems.Count, pixel) is not { } plot)
        {
            return;
        }

        var contextMenu = GetContextMenu(plot);
        contextMenu.PlacementRect = new(pixel.X, pixel.Y, 1, 1);
        contextMenu.Open(_control);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => PlotMenuOperations.Reset(ContextMenuItems, GetDefaultContextMenuItems());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear() => ContextMenuItems.Clear();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(string label, Action<PlotModel> action) => PlotMenuOperations.Add(ContextMenuItems, label, action);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddSeparator() => PlotMenuOperations.AddSeparator(ContextMenuItems);

    /// <summary>Writes to the clipboard, and reports whether that worked.</summary>
    /// <param name="write">Writes to the clipboard.</param>
    /// <returns>False if the clipboard refused, for example while another program holds it.</returns>
    internal static async Task<bool> TryWriteClipboardAsync(Func<Task> write)
    {
        try
        {
            await write();
            return true;
        }
        catch (Exception exception) when (exception is ExternalException or TimeoutException)
        {
            return false;
        }
    }

    /// <summary>Raises the fault of a task that nothing awaits on the UI thread, where the application handles errors.</summary>
    /// <param name="task">The task.</param>
    internal static void RaiseFault(Task task) =>
        _ = task.ContinueWith(
            static faulted => Dispatcher.UIThread.Post(
                static fault => ExceptionDispatchInfo.Throw((Exception)fault!),
                faulted.Exception!.InnerException,
                DispatcherPriority.Normal),
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);

    /// <summary>Gets what the save dialog offers.</summary>
    /// <param name="suggestedName">The file name the dialog starts with.</param>
    /// <returns>The options.</returns>
    internal static FilePickerSaveOptions CreateSaveOptions(string suggestedName) =>
        new() { SuggestedFileName = suggestedName, FileTypeChoices = FilePickerFileTypes };

    /// <summary>Writes the plot image at the size it was last drawn. A path that cannot be written is logged and ignored.</summary>
    /// <param name="plot">The plot to save.</param>
    /// <param name="path">The chosen file, or <see langword="null"/> when none was chosen.</param>
    internal static void SaveImage(PlotModel plot, string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        if (PlotMenuOperations.SaveImage(plot, path) is { } error)
        {
            Debug.WriteLine(error);
        }
    }

    /// <summary>Creates a bitmap and writes it to the clipboard.</summary>
    /// <param name="plot">The plot to copy.</param>
    /// <returns>A task that completes after the clipboard operation finishes.</returns>
    private async Task WriteToClipboardAsync(PlotModel plot)
    {
        if (!DrawnPlotSize.TryGet(plot, out var width, out var height) || TopLevel.GetTopLevel(_control)?.Clipboard is not { } clipboard)
        {
            return;
        }

        using var image = plot.GetImage(width, height);
        var bytes = image.GetImageBytes(ImageFormat.Bmp);

        var pixels = Marshal.AllocHGlobal(bytes.Length - BitmapHeader.FileHeaderSize);
        try
        {
            Marshal.Copy(bytes, BitmapHeader.FileHeaderSize, pixels, bytes.Length - BitmapHeader.FileHeaderSize);

            // Plot bitmaps are always blue first with premultiplied alpha, whatever the image itself uses.
            // The clipboard reads the picture when something is pasted, so it must not be disposed here.
            Bitmap bitmap = new(
                AvaPixelFormat.Bgra8888,
                AlphaFormat.Premul,
                pixels,
                new(width, height),
                global::Avalonia.Vector.Zero,
                image.Width * BytesPerPixel);
            _ = await TryWriteClipboardAsync(() => clipboard.SetValueAsync(DataFormat.Bitmap, bitmap));
        }
        finally
        {
            Marshal.FreeHGlobal(pixels);
        }
    }

    /// <summary>Runs the save dialog and writes the selected image.</summary>
    /// <param name="plot">The plot to save.</param>
    /// <returns>A task that completes after the dialog and save operation finish.</returns>
    private async Task OpenSaveImageDialogAsync(PlotModel plot)
    {
        var topLevel = TopLevel.GetTopLevel(_control);
        if (topLevel is null)
        {
            return;
        }

        SaveImage(plot, await PickSavePathAsync(topLevel));
    }

    /// <summary>Asks the user where to save the image.</summary>
    /// <param name="topLevel">The window that owns the dialog.</param>
    /// <returns>The chosen path, or <see langword="null"/> when none was chosen.</returns>
    [ExcludeFromCodeCoverage]
    private async Task<string?> PickSavePathAsync(TopLevel topLevel)
    {
        var destinationFile = await topLevel.StorageProvider.SaveFilePickerAsync(CreateSaveOptions(DefaultSaveImageFilename));
        return destinationFile?.TryGetLocalPath();
    }
}
