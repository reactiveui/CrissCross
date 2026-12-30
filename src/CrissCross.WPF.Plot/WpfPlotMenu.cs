// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using PlotModel = CrissCross.Plot.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Provides the WPF plot context menu.</summary>
[System.Diagnostics.DebuggerDisplay("WpfPlotMenu: {DefaultSaveImageFilename}")]
public class WpfPlotMenu : IPlotMenu
{
    /// <summary>The control that owns the menu.</summary>
    private readonly IWpfPlot _control;

    /// <summary>Initializes a new instance of the <see cref="WpfPlotMenu"/> class.</summary>
    /// <param name="control">The control that owns the menu.</param>
    public WpfPlotMenu(IWpfPlot control)
    {
        ArgumentExceptionHelper.ThrowIfNull(control);
        _control = control;
        Reset();
    }

    /// <summary>Gets or sets the default image file name.</summary>
    public string DefaultSaveImageFilename { get; set; } = "Plot.png";

    /// <inheritdoc/>
    public List<ContextMenuItem> ContextMenuItems { get; set; } = new();

    /// <summary>Copies the plot's most recently rendered size to the clipboard.</summary>
    /// <param name="plot">The plot to copy.</param>
    /// <remarks>The clipboard is left as it is when the plot has not been drawn, or when another program holds the clipboard.</remarks>
    public static void CopyImageToClipboard(PlotModel plot)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        if (!DrawnPlotSize.TryGet(plot, out var width, out var height))
        {
            return;
        }

        _ = TryWriteClipboard(Clipboard.SetImage, plot.GetBitmapImage(width, height));
    }

    /// <summary>Creates the default context-menu items.</summary>
    /// <returns>The default menu items.</returns>
    public ContextMenuItem[] GetDefaultContextMenuItems()
    {
        ContextMenuItem saveImage = new() { Label = "Save Image", OnInvoke = OpenSaveImageDialog };

        ContextMenuItem copyImage = new() { Label = "Copy to Clipboard", OnInvoke = CopyImageToClipboard };

        ContextMenuItem autoscale = new() { Label = "Autoscale", OnInvoke = Autoscale, };

        ContextMenuItem newWindow = new() { Label = "Open in New Window", OnInvoke = OpenInNewWindow, };

        return [
            saveImage,
            copyImage,
            autoscale,
            newWindow,
        ];
    }

    /// <summary>Creates a context menu for a plot.</summary>
    /// <param name="plot">The plot for menu actions.</param>
    /// <returns>The context menu.</returns>
    public ContextMenu GetContextMenu(PlotModel plot)
    {
        ContextMenu menu = new();

        foreach (var curr in ContextMenuItems)
        {
            if (curr.IsSeparator)
            {
                _ = menu.Items.Add(new Separator());
            }
            else
            {
                MenuItem menuItem = new() { Header = curr.Label };
                menuItem.Click += (s, e) => curr.OnInvoke(plot);
                _ = menu.Items.Add(menuItem);
            }
        }

        return menu;
    }

    /// <inheritdoc/>
    public void ShowContextMenu(Pixel pixel)
    {
        if (PlotMenuOperations.PlotForMenu(_control, ContextMenuItems.Count, pixel) is not { } plot)
        {
            return;
        }

        PlaceAtPointer(GetContextMenu(plot), _control.Host).IsOpen = true;
    }

    /// <summary>Prompts for an image file and saves the plot.</summary>
    /// <param name="plot">The plot to save.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void OpenSaveImageDialog(PlotModel plot) =>
        SaveChosenImage(plot, DefaultSaveImageFilename, PromptForImagePath, ShowError);

    /// <summary>Autoscales the plot and refreshes the control.</summary>
    /// <param name="plot">The plot to autoscale.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Autoscale(PlotModel plot) => PlotMenuOperations.Autoscale(_control, plot);

    /// <summary>Opens the plot in an interactive window.</summary>
    /// <param name="plot">The plot to display.</param>
    public void OpenInNewWindow(PlotModel plot)
    {
        WpfPlotViewer.Launch(plot, "Interactive Plot");
        _control.Refresh();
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
    /// <typeparam name="T">The kind of value written.</typeparam>
    /// <param name="write">Writes the value to the clipboard.</param>
    /// <param name="value">The value to write.</param>
    /// <returns>False if the clipboard refused, for example while another program holds it.</returns>
    internal static bool TryWriteClipboard<T>(Action<T> write, T value)
    {
        try
        {
            write(value);
            return true;
        }
        catch (ExternalException)
        {
            return false;
        }
    }

    /// <summary>Saves a plot to the file that the user chooses, and reports a failure.</summary>
    /// <param name="plot">The plot to save.</param>
    /// <param name="fileName">The file name offered at first.</param>
    /// <param name="prompt">Asks for a path, given the file name; returns null if the user cancels.</param>
    /// <param name="showError">Shows a failure message.</param>
    internal static void SaveChosenImage(PlotModel plot, string fileName, Func<string, string?> prompt, Action<string> showError)
    {
        if (prompt(fileName) is not { } path || PlotMenuOperations.SaveImage(plot, path) is not { } error)
        {
            return;
        }

        showError(error);
    }

    /// <summary>Creates the save dialog for a plot image without showing it.</summary>
    /// <param name="fileName">The file name offered at first.</param>
    /// <returns>The dialog.</returns>
    internal static SaveFileDialog CreateSaveDialog(string fileName) => new()
    {
        FileName = fileName,
        Filter = "PNG Files (*.png)|*.png"
                 + "|JPEG Files (*.jpg, *.jpeg)|*.jpg;*.jpeg"
                 + "|BMP Files (*.bmp)|*.bmp"
                 + "|WebP Files (*.webp)|*.webp"
                 + "|SVG Files (*.svg)|*.svg"
                 + "|All files (*.*)|*.*",
    };

    /// <summary>Reads the outcome of the save dialog.</summary>
    /// <param name="result">The dialog result.</param>
    /// <param name="fileName">The dialog's file name.</param>
    /// <returns>The chosen path, or null if the user cancels.</returns>
    internal static string? ChosenPath(bool? result, string fileName) =>
        result is true && !string.IsNullOrEmpty(fileName) ? fileName : null;

    /// <summary>Places a context menu where the pointer is, without opening it.</summary>
    /// <param name="menu">The menu to place.</param>
    /// <param name="target">The control that the menu belongs to.</param>
    /// <returns>The same menu, placed.</returns>
    internal static ContextMenu PlaceAtPointer(ContextMenu menu, UIElement target)
    {
        menu.PlacementTarget = target;
        menu.Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint;
        return menu;
    }

    /// <summary>Asks the user where to save an image.</summary>
    /// <param name="fileName">The file name offered at first.</param>
    /// <returns>The chosen path, or null if the user cancels.</returns>
    [ExcludeFromCodeCoverage]
    private static string? PromptForImagePath(string fileName)
    {
        var dialog = CreateSaveDialog(fileName);
        return ChosenPath(dialog.ShowDialog(), dialog.FileName);
    }

    /// <summary>Shows an error message.</summary>
    /// <param name="message">The message.</param>
    [ExcludeFromCodeCoverage]
    private static void ShowError(string message) =>
        _ = MessageBox.Show(message, "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
}
