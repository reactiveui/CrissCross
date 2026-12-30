// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CrissCross.Plot;
using DrawnPlot = CrissCross.Plot.Plot;
using PlotImageFormat = CrissCross.Plot.ImageFormat;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>What the context menu of a plot does that is the same in every UI framework.</summary>
/// <remarks>Each framework builds its own menu control and file dialog, then calls these methods for the items of the
/// menu and for the work behind them.</remarks>
internal static class PlotMenuOperations
{
    /// <summary>The text shown when the name of a file to save does not end in an image format.</summary>
    internal const string UnsupportedFormatError = "Unsupported image file format";

    /// <summary>Gets the plot that a context menu opened at a position acts on.</summary>
    /// <param name="control">The plot control.</param>
    /// <param name="itemCount">The number of items in the menu.</param>
    /// <param name="pixel">The position of the pointer on the control.</param>
    /// <returns>The plot, or null when no plot is there or the menu has no items.</returns>
    internal static DrawnPlot? PlotForMenu(IPlotControl control, int itemCount, Pixel pixel)
    {
        var plot = control.GetPlotAtPixel(pixel);
        return itemCount == 0 ? null : plot;
    }

    /// <summary>Saves the picture of a plot to a file, at the size it was last drawn.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="path">The file to write. Its extension chooses the image format.</param>
    /// <returns>The reason the picture was not saved, or null when it was.</returns>
    internal static string? SaveImage(DrawnPlot plot, string path)
    {
        PlotImageFormat format;
        try
        {
            format = ImageFormats.FromFilename(path);
        }
        catch (ArgumentException)
        {
            return UnsupportedFormatError;
        }

        try
        {
            if (!DrawnPlotSize.TryGet(plot, out var width, out var height))
            {
                return DrawnPlotSize.NotDrawnSaveError;
            }

            _ = plot.Save(path, width, height, format);
            return null;
        }
        catch (Exception exception) when (IsSaveFailure(exception))
        {
            return $"Image save failed: {exception.Message}";
        }
    }

    /// <summary>Tells whether an exception is one that writing a file is expected to throw.</summary>
    /// <param name="exception">The exception.</param>
    /// <returns><see langword="true"/> for a failure of the file system or of the image format.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool IsSaveFailure(Exception exception) => exception is IOException or UnauthorizedAccessException or NotSupportedException;

    /// <summary>Fits the axes of a plot to its data and draws the control again.</summary>
    /// <param name="control">The plot control.</param>
    /// <param name="plot">The plot to scale.</param>
    internal static void Autoscale(IPlotControl control, DrawnPlot plot)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        plot.Axes.AutoScale();
        control.Refresh();
    }

    /// <summary>Puts the items that a menu starts with in place of the ones it has.</summary>
    /// <param name="items">The items of the menu.</param>
    /// <param name="defaults">The items that the menu starts with.</param>
    internal static void Reset(List<ContextMenuItem> items, ContextMenuItem[] defaults)
    {
        items.Clear();
        items.AddRange(defaults);
    }

    /// <summary>Adds an item that runs an action to a menu.</summary>
    /// <param name="items">The items of the menu.</param>
    /// <param name="label">The text of the item.</param>
    /// <param name="action">What the item does to the plot under the menu.</param>
    internal static void Add(List<ContextMenuItem> items, string label, Action<DrawnPlot> action)
    {
        ArgumentExceptionHelper.ThrowIfNull(action);
        items.Add(new() { Label = label, OnInvoke = action });
    }

    /// <summary>Adds a line that separates two groups of items to a menu.</summary>
    /// <param name="items">The items of the menu.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void AddSeparator(List<ContextMenuItem> items) => items.Add(new() { IsSeparator = true });
}
