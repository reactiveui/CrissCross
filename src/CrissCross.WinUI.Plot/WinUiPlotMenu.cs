// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;
using PlotModel = CrissCross.Plot.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>The context menu of a <see cref="WinUiPlot"/>: save, copy, autoscale and open in a new window, plus the items you add.</summary>
[System.Diagnostics.DebuggerDisplay("WinUiPlotMenu: {DefaultSaveImageFilename}")]
public partial class WinUiPlotMenu : IPlotMenu
{
    /// <summary>The control the menu belongs to.</summary>
    private readonly WinUiPlot _control;

    /// <summary>Shows a plot in a window of its own, with a title.</summary>
    private readonly Func<PlotModel, string, Window> _launchViewer;

    /// <summary>Initializes a new instance of the <see cref="WinUiPlotMenu"/> class.</summary>
    /// <param name="control">The control the menu belongs to.</param>
    public WinUiPlotMenu(WinUiPlot control)
        : this(control, WinUiPlotViewer.Launch)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="WinUiPlotMenu"/> class that opens new windows its own way.</summary>
    /// <param name="control">The control the menu belongs to.</param>
    /// <param name="launchViewer">Shows a plot in a window of its own, with a title.</param>
    internal WinUiPlotMenu(WinUiPlot control, Func<PlotModel, string, Window> launchViewer)
    {
        ArgumentExceptionHelper.ThrowIfNull(control);
        _control = control;
        _launchViewer = launchViewer;
        Reset();
    }

    /// <summary>Gets or sets the file name first offered when an image is saved.</summary>
    public string DefaultSaveImageFilename { get; set; } = "Plot.png";

    /// <summary>Gets or sets the items of the menu, in the order they are shown.</summary>
    public List<ContextMenuItem> ContextMenuItems { get; set; } = [];

    /// <summary>Gets the items a new menu starts with.</summary>
    /// <returns>Save, copy, autoscale and open in a new window.</returns>
    public ContextMenuItem[] GetDefaultContextMenuItems()
    {
        ContextMenuItem saveImage = new() { Label = "Save Image", OnInvoke = OpenSaveImageDialog };
        ContextMenuItem copyImage = new() { Label = "Copy to Clipboard", OnInvoke = CopyToClipboard };
        ContextMenuItem autoscale = new() { Label = "Autoscale", OnInvoke = Autoscale };
        ContextMenuItem newWindow = new() { Label = "Open in New Window", OnInvoke = OpenInNewWindow };
        return [saveImage, copyImage, autoscale, newWindow];
    }

    /// <summary>Makes the WinUI menu for a plot from <see cref="ContextMenuItems"/>.</summary>
    /// <param name="plot">The plot the items act on.</param>
    /// <returns>The menu.</returns>
    public MenuFlyout GetContextMenu(PlotModel plot)
    {
        MenuFlyout menu = new();
        foreach (var item in ContextMenuItems)
        {
            if (item.IsSeparator)
            {
                menu.Items.Add(new MenuFlyoutSeparator());
                continue;
            }

            MenuFlyoutItem menuItem = new() { Text = item.Label };
            menuItem.Click += (_, _) => item.OnInvoke(plot);
            menu.Items.Add(menuItem);
        }

        return menu;
    }

    /// <summary>Shows the menu at a position, for the plot under that position.</summary>
    /// <param name="pixel">The position, in device pixels.</param>
    public void ShowContextMenu(Pixel pixel)
    {
        if (PlotMenuOperations.PlotForMenu(_control, ContextMenuItems.Count, pixel) is not { } plot)
        {
            return;
        }

        GetContextMenu(plot).ShowAt(_control, ToLayoutPoint(pixel, _control.DisplayScale));
    }

    /// <summary>Asks where to save the plot as an image, then saves it.</summary>
    /// <param name="plot">The plot.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void OpenSaveImageDialog(PlotModel plot) => _ = SaveChosenImageAsync(plot, PickSavePathAsync);

    /// <summary>Copies the plot to the clipboard as a picture, at the size it was last drawn.</summary>
    /// <param name="plot">The plot.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyToClipboard(PlotModel plot) => _ = CopyToClipboardAsync(plot);

    /// <summary>Fits the axes to the data.</summary>
    /// <param name="plot">The plot.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Autoscale(PlotModel plot) => PlotMenuOperations.Autoscale(_control, plot);

    /// <summary>Shows the plot in a window of its own.</summary>
    /// <param name="plot">The plot.</param>
    public void OpenInNewWindow(PlotModel plot)
    {
        _ = _launchViewer(plot, "Interactive Plot");
        _control.Refresh();
    }

    /// <summary>Gets the layout position of a position in device pixels.</summary>
    /// <param name="pixel">The position, in device pixels.</param>
    /// <param name="displayScale">The number of device pixels for each layout unit.</param>
    /// <returns>The position in layout units.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Windows.Foundation.Point ToLayoutPoint(Pixel pixel, float displayScale) => new(pixel.X / displayScale, pixel.Y / displayScale);

    /// <summary>Asks for a path and saves the plot there.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="pickPath">Asks the user for the path. It gives <see langword="null"/> when the user cancels.</param>
    /// <returns>What went wrong, or <see langword="null"/> when the image was saved or the user cancelled.</returns>
    internal static async Task<string?> SaveChosenImageAsync(PlotModel plot, Func<Task<string?>> pickPath)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        return await pickPath() is { Length: > 0 } path ? PlotMenuOperations.SaveImage(plot, path) : null;
    }

    /// <summary>Runs a clipboard write, which fails when another program holds the clipboard.</summary>
    /// <param name="write">The write.</param>
    /// <returns>Whether the clipboard took the content.</returns>
    internal static bool TryWriteClipboard(Action write)
    {
        try
        {
            write();
            return true;
        }
        catch (COMException)
        {
            return false;
        }
    }

    /// <summary>Makes the clipboard content for a picture.</summary>
    /// <param name="image">The encoded picture.</param>
    /// <returns>The content.</returns>
    internal static async Task<DataPackage> CreatePicturePackageAsync(byte[] image)
    {
        // The clipboard reads the stream when something is pasted, so it is not disposed here.
        InMemoryRandomAccessStream stream = new();
        _ = await stream.WriteAsync(image.AsBuffer());
        DataPackage package = new();
        package.SetBitmap(RandomAccessStreamReference.CreateFromStream(stream));
        return package;
    }

    /// <summary>Copies the plot to the clipboard.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>Whether the picture reached the clipboard.</returns>
    internal static async Task<bool> CopyToClipboardAsync(PlotModel plot)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        if (!DrawnPlotSize.TryGet(plot, out var width, out var height))
        {
            return false;
        }

        var package = await CreatePicturePackageAsync(plot.GetImageBytes(width, height));
        return TryWriteClipboard(() => Clipboard.SetContent(package));
    }

    /// <summary>Adds the picture formats a plot can be saved in.</summary>
    /// <param name="choices">The extensions of each format, under its name.</param>
    internal static void AddFileTypes(IDictionary<string, IList<string>> choices)
    {
        choices.Add("PNG Files", [".png"]);
        choices.Add("JPEG Files", [".jpg", ".jpeg"]);
        choices.Add("BMP Files", [".bmp"]);
        choices.Add("WebP Files", [".webp"]);
        choices.Add("SVG Files", [".svg"]);
    }

    /// <summary>Asks the user where to save an image.</summary>
    /// <returns>The path, or <see langword="null"/> when the user cancels.</returns>
    [ExcludeFromCodeCoverage]
    private async Task<string?> PickSavePathAsync()
    {
        FileSavePicker picker = new() { SuggestedStartLocation = PickerLocationId.PicturesLibrary, SuggestedFileName = Path.GetFileNameWithoutExtension(DefaultSaveImageFilename) };
        AddFileTypes(picker.FileTypeChoices);
        WinRT.Interop.InitializeWithWindow.Initialize(
            picker,
            Microsoft.UI.Win32Interop.GetWindowFromWindowId(_control.XamlRoot.ContentIslandEnvironment.AppWindowId));
        return (await picker.PickSaveFileAsync())?.Path;
    }
}
