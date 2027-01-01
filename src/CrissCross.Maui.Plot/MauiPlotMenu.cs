// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using CrissCross.Plot;
using Microsoft.Maui.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Provides plot context-menu actions for the native MAUI control.</summary>
[System.Diagnostics.DebuggerDisplay("MauiPlotMenu: {ContextMenuItems}")]
public class MauiPlotMenu : IPlotMenu
{
    /// <summary>The title of a dialog that reports a failure.</summary>
    private const string ErrorTitle = "Error";

    /// <summary>The zoom multiplier for the zoom-in action.</summary>
    private const double ZoomInFactor = 1.5;

    /// <summary>The zoom multiplier for the zoom-out action.</summary>
    private const double ZoomOutFactor = 0.5;

    /// <summary>The last of the control characters, which start at zero.</summary>
    private const char LastControlCharacter = '\u001F';

    /// <summary>The printable characters that a Windows file name cannot contain, including both path separators.</summary>
    private static readonly SearchValues<char> ForbiddenFileNameCharacters = SearchValues.Create("\"*/:<>?\\|");

    /// <summary>The names that Windows reserves for devices.</summary>
    private static readonly HashSet<string> DeviceNames =
    [
        with(StringComparer.OrdinalIgnoreCase),
        "CON", "PRN", "AUX", "NUL", "CONIN$", "CONOUT$",
        "COM0", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9", "COM\u00B9", "COM\u00B2", "COM\u00B3",
        "LPT0", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9", "LPT\u00B9", "LPT\u00B2", "LPT\u00B3",
    ];

    /// <summary>The plot control that owns this menu.</summary>
    private readonly MauiPlot _control;

    /// <summary>The time provider used to generate default image names.</summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>Initializes a new instance of the <see cref="MauiPlotMenu"/> class using the system clock.</summary>
    /// <param name="plot">The plot control that owns this menu.</param>
    public MauiPlotMenu(MauiPlot plot)
        : this(plot, TimeProvider.System)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MauiPlotMenu"/> class.</summary>
    /// <param name="plot">The plot control that owns this menu.</param>
    /// <param name="timeProvider">The time provider used for default image names.</param>
    public MauiPlotMenu(MauiPlot plot, TimeProvider timeProvider)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        ArgumentExceptionHelper.ThrowIfNull(timeProvider);
        _control = plot;
        _timeProvider = timeProvider;
        Reset();
    }

    /// <summary>Gets or sets the context-menu items displayed by this menu.</summary>
    public List<ContextMenuItem> ContextMenuItems { get; set; } = [];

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

    /// <inheritdoc/>
    public void ShowContextMenu(Pixel pixel)
    {
        if (PlotMenuOperations.PlotForMenu(_control, ContextMenuItems.Count, pixel) is not { } plot)
        {
            return;
        }

        FlyoutBase.SetContextFlyout(_control, GetContextMenu(plot));
    }

    /// <summary>Creates the default context-menu items.</summary>
    /// <returns>The default context-menu items.</returns>
    public ContextMenuItem[] GetDefaultContextMenuItems()
    {
        ContextMenuItem saveImage = new() { Label = "Save Image", OnInvoke = SaveImageDialog };
        ContextMenuItem autoscale = new() { Label = "Autoscale", OnInvoke = Autoscale };
        ContextMenuItem zoomIn = new() { Label = "Zoom In", OnInvoke = ZoomIn };
        ContextMenuItem zoomOut = new() { Label = "Zoom Out", OnInvoke = ZoomOut };

        return [saveImage, new() { IsSeparator = true }, autoscale, zoomIn, zoomOut];
    }

    /// <summary>Creates a MAUI flyout for the specified plot.</summary>
    /// <param name="plot">The plot targeted by menu actions.</param>
    /// <returns>The context-menu flyout.</returns>
    public MenuFlyout GetContextMenu(PlotModel plot)
    {
        MenuFlyout flyout = [];

        foreach (var item in ContextMenuItems)
        {
            if (item.IsSeparator)
            {
                flyout.Add(new MenuFlyoutSeparator());
            }
            else
            {
                MenuFlyoutItem menuItem = new() { Text = item.Label };
                menuItem.Clicked += (_, _) => item.OnInvoke(plot);
                flyout.Add(menuItem);
            }
        }

        return flyout;
    }

    /// <summary>Autoscales the target plot and refreshes the control.</summary>
    /// <param name="plot">The plot to autoscale.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Autoscale(PlotModel plot) => PlotMenuOperations.Autoscale(_control, plot);

    /// <summary>Zooms the target plot in and refreshes the control.</summary>
    /// <param name="plot">The plot to zoom.</param>
    public void ZoomIn(PlotModel plot)
    {
        plot.Axes.Zoom(ZoomInFactor, ZoomInFactor);
        _control.Refresh();
    }

    /// <summary>Zooms the target plot out and refreshes the control.</summary>
    /// <param name="plot">The plot to zoom.</param>
    public void ZoomOut(PlotModel plot)
    {
        plot.Axes.Zoom(ZoomOutFactor, ZoomOutFactor);
        _control.Refresh();
    }

    /// <summary>Starts the asynchronous image-save dialog for a menu action.</summary>
    /// <param name="plot">The plot to save.</param>
    public void SaveImageDialog(PlotModel plot)
    {
        if (Application.Current is not { Windows.Count: > 0 } application || application.Windows[0].Page is not { } page)
        {
            return;
        }

        _ = ShowSaveDialogsAsync(plot, page, GetDefaultFileName(_timeProvider.GetLocalNow()));
    }

    /// <summary>Gets the name offered for a picture saved at a moment.</summary>
    /// <param name="moment">The local time.</param>
    /// <returns>The name, without an extension, dated by the Gregorian calendar on every machine.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GetDefaultFileName(DateTimeOffset moment) =>
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Plot_{moment:yyyyMMdd_HHmmss}");

    /// <summary>Gets the file name for a picture.</summary>
    /// <param name="requestedName">A typed name that <see cref="GetFileNameError"/> accepts.</param>
    /// <param name="defaultName">The name to use when the user typed none.</param>
    /// <param name="extension">The extension of the chosen format, with its dot.</param>
    /// <returns>The file name.</returns>
    internal static string GetFileName(string? requestedName, string defaultName, string extension)
    {
        if (string.IsNullOrWhiteSpace(requestedName))
        {
            return defaultName + extension;
        }

        // Only the extension of a picture is replaced, because a name such as "Results 1.5" has a dot of its own.
        return Path.GetExtension(requestedName).ToUpperInvariant() is ".PNG" or ".JPG" or ".JPEG" or ".BMP" or ".WEBP" or ".SVG"
            ? Path.ChangeExtension(requestedName, extension)
            : requestedName + extension;
    }

    /// <summary>Gets the reason a typed file name cannot be used.</summary>
    /// <param name="requestedName">The name that the user typed.</param>
    /// <returns>The reason, or <see langword="null"/> when the name can be used.</returns>
    internal static string? GetFileNameError(string requestedName)
    {
        // A blank name is replaced by the default name.
        if (string.IsNullOrWhiteSpace(requestedName))
        {
            return null;
        }

        // The rules are those of Windows on every platform, so a saved picture can be copied to a Windows computer.
        var name = requestedName.AsSpan();
        if (name.ContainsAnyInRange('\0', LastControlCharacter))
        {
            return "A file name cannot contain control characters.";
        }

        var forbidden = name.IndexOfAny(ForbiddenFileNameCharacters);
        if (forbidden >= 0)
        {
            return $"A file name cannot contain '{name[forbidden]}'.";
        }

        // Windows treats a device name as the device even with an extension or spaces after it.
        var dot = name.IndexOf('.');
        var stem = (dot < 0 ? name : name[..dot]).TrimEnd(' ').ToString();
        return DeviceNames.Contains(stem) ? $"Windows reserves the name '{stem}' for a device. Choose another name." : null;
    }

    /// <summary>Saves a picture of a plot under the name that the user typed.</summary>
    /// <param name="plot">The plot to save.</param>
    /// <param name="folder">The folder, which is created when it is missing.</param>
    /// <param name="requestedName">The name that the user typed.</param>
    /// <param name="defaultName">The name to use when the user typed none.</param>
    /// <param name="extension">The extension of the chosen format, with its dot.</param>
    /// <returns>The title and text of the message to show.</returns>
    internal static DialogMessage SaveRequestedImage(PlotModel plot, string folder, string requestedName, string defaultName, string extension) =>
        GetFileNameError(requestedName) is { } error
            ? new(ErrorTitle, error)
            : SaveImage(plot, folder, GetFileName(requestedName, defaultName, extension));

    /// <summary>Saves a picture of a plot, at the size it was last drawn, in the format of the file's extension.</summary>
    /// <param name="plot">The plot to save.</param>
    /// <param name="folder">The folder, which is created when it is missing.</param>
    /// <param name="fileName">The file name.</param>
    /// <returns>The title and text of the message to show.</returns>
    internal static DialogMessage SaveImage(PlotModel plot, string folder, string fileName)
    {
        if (!DrawnPlotSize.TryGet(plot, out var width, out var height))
        {
            return new(ErrorTitle, DrawnPlotSize.NotDrawnSaveError);
        }

        var filePath = Path.Combine(folder, fileName);
        try
        {
            _ = Directory.CreateDirectory(folder);
            _ = plot.Save(filePath, width, height);
            return new("Success", $"Image saved to {filePath}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            return new(ErrorTitle, $"Image save failed: {exception.Message}");
        }
    }

    /// <summary>Asks for an image format and then a file name, saves the plot and reports the result.</summary>
    /// <param name="plot">The plot to save.</param>
    /// <param name="dialogs">The dialogs to ask and report with.</param>
    /// <param name="folder">The folder the picture goes in.</param>
    /// <param name="defaultName">The file name to use when the user types none.</param>
    /// <returns>A task that completes after the dialogs are closed.</returns>
    internal static async Task SaveThroughDialogsAsync(PlotModel plot, SaveDialogs dialogs, string folder, string defaultName)
    {
        string[] formats = ["PNG Files .png", "JPEG Files .jpg", "BMP Files .bmp", "WebP Files .webp", "SVG Files .svg"];
        var selectedFormat = await dialogs.ChooseFormat(formats);
        if (string.IsNullOrWhiteSpace(selectedFormat))
        {
            return;
        }

        var requestedName = await dialogs.AskName(defaultName);
        if (requestedName is null)
        {
            return;
        }

        await dialogs.Report(SaveRequestedImage(plot, folder, requestedName, defaultName, Path.GetExtension(selectedFormat)));
    }

    /// <summary>Asks for an image format and file name on a page, then saves the plot to the pictures folder.</summary>
    /// <param name="plot">The plot to save.</param>
    /// <param name="page">The page that displays dialogs.</param>
    /// <param name="defaultName">The file name to use when the user types none.</param>
    /// <returns>A task that completes after the dialogs are closed.</returns>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task ShowSaveDialogsAsync(PlotModel plot, Page page, string defaultName) =>
        SaveThroughDialogsAsync(
            plot,
            new(
                formats => page.DisplayActionSheetAsync("Select a format", null, null, formats),
                placeholder => page.DisplayPromptAsync("File name", "Enter the file name", placeholder: placeholder),
                message => page.DisplayAlertAsync(message.Title, message.Message, "OK")),
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            defaultName);

    /// <summary>The dialogs that saving a picture goes through.</summary>
    /// <param name="ChooseFormat">Offers the formats and gives the chosen one, or nothing.</param>
    /// <param name="AskName">Asks for a file name, showing the default one, and gives <see langword="null"/> when cancelled.</param>
    /// <param name="Report">Shows the result.</param>
    internal readonly record struct SaveDialogs(
        Func<string[], Task<string?>> ChooseFormat,
        Func<string, Task<string?>> AskName,
        Func<DialogMessage, Task> Report);
}
