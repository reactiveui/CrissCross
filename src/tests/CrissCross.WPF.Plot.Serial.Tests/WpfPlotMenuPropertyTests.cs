// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using CrissCross.Plot;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the plot context menu over generated input.</summary>
public sealed class WpfPlotMenuPropertyTests
{
    /// <summary>The width and height of a drawn plot.</summary>
    private const int Size = 300;

    /// <summary>A position or limit well outside the plot.</summary>
    private const int Outside = 600;

    /// <summary>The smallest drawn plot side.</summary>
    private const int Smallest = 100;

    /// <summary>The label of an added item.</summary>
    private const string Item = "Item";

    /// <summary>The file name of a saved image.</summary>
    private const string ImageName = "plot.png";

    /// <summary>The most reads of the clipboard before a copy counts as missing.</summary>
    private const int ClipboardReads = 100;

    /// <summary>The error that Windows gives while another program holds the clipboard.</summary>
    private const int CannotOpenClipboard = unchecked((int)0x800401D0);

    /// <summary>The labels of the default items.</summary>
    private static readonly string[] DefaultLabels = ["Save Image", "Copy to Clipboard", "Autoscale", "Open in New Window"];

    /// <summary>A change to the menu.</summary>
    private enum Step
    {
        /// <summary>Add an item.</summary>
        Add = 0,

        /// <summary>Add a separator.</summary>
        Separator = 1,

        /// <summary>Remove all items.</summary>
        Clear = 2,

        /// <summary>Assign a new list.</summary>
        Replace = 3,
    }

    /// <summary>What the user chooses in the save dialog.</summary>
    private enum Choice
    {
        /// <summary>The dialog is cancelled.</summary>
        Cancel = 0,

        /// <summary>A file that can be written.</summary>
        Known = 1,

        /// <summary>A format that is not supported.</summary>
        Unknown = 2,

        /// <summary>A directory that does not exist.</summary>
        MissingDirectory = 3,
    }

    /// <summary>Checks a new or reset menu holds exactly the default items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConstructorAndReset_GiveTheDefaultItems()
    {
        var done = await ChartGen.Holds(
            Gen.Bool.Array[0, ChartGen.Longest],
            static changes =>
            {
                WpfPlotMenu menu = new(new PlotControl());
                var isNew = HasDefaults(menu.ContextMenuItems);
                foreach (var add in changes)
                {
                    if (add)
                    {
                        menu.AddSeparator();
                    }
                    else
                    {
                        menu.Clear();
                    }
                }

                menu.Reset();
                return isNew && HasDefaults(menu.ContextMenuItems) && HasDefaults(menu.GetDefaultContextMenuItems());
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the menu behaves like a list under added items, separators, clearing and replacing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_AddSeparator_Clear_FollowAList()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Step>(), ChartGen.Name, Drawn.Of).Array[0, ChartGen.Longest],
            static operations =>
            {
                WpfPlotMenu menu = new(new PlotControl());
                List<LabelAndSeparator> model = [];
                menu.ContextMenuItems = [];
                foreach (var (operation, label) in operations)
                {
                    switch (operation)
                    {
                        case Step.Add:
                        {
                            menu.Add(label, static _ => { });
                            model.Add(new(label, false));
                            break;
                        }

                        case Step.Separator:
                        {
                            menu.AddSeparator();
                            model.Add(new(null, true));
                            break;
                        }

                        case Step.Clear:
                        {
                            menu.Clear();
                            model.Clear();
                            break;
                        }

                        default:
                        {
                            menu.ContextMenuItems = [new() { Label = label }];
                            model.Clear();
                            model.Add(new(label, false));
                            break;
                        }
                    }
                }

                var isSame = menu.ContextMenuItems.Count == model.Count;
                for (var i = 0; isSame && i < model.Count; i++)
                {
                    var item = menu.ContextMenuItems[i];
                    isSame = item.IsSeparator == model[i].Separator && (model[i].Separator || item.Label == model[i].Label);
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the built menu shows each item, and clicking one runs its action on the given plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetContextMenu_RunsTheClickedAction()
    {
        var done = await ChartGen.Holds(
            Gen.Bool.Array[1, ChartGen.Longest],
            static separators =>
            {
                var control = new PlotControl();
                WpfPlotMenu menu = new(control);
                menu.Clear();
                var ran = -1;
                CrissCross.Plot.Plot? given = null;
                for (var i = 0; i < separators.Length; i++)
                {
                    var index = i;
                    if (separators[i])
                    {
                        menu.AddSeparator();
                        continue;
                    }

                    menu.Add(Item, plot =>
                    {
                        ran = index;
                        given = plot;
                    });
                }

                var shown = menu.GetContextMenu(control.Plot);
                var isSame = shown.Items.Count == separators.Length;
                for (var i = 0; isSame && i < separators.Length; i++)
                {
                    if (shown.Items[i] is not MenuItem item)
                    {
                        isSame = separators[i] && shown.Items[i] is Separator;
                        continue;
                    }

                    item.RaiseEvent(new(MenuItem.ClickEvent));
                    isSame = !separators[i] && ran == i && ReferenceEquals(given, control.Plot) && (string)item.Header == Item;
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a menu opens only for a position on the plot, and only when it has items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowContextMenu_NeedsAPlotAndItems()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[-Size, Outside], Gen.Int[-Size, Outside], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (x, y, hasItems) = input;
                var control = DrawnControl();
                WpfPlotMenu menu = new(control);
                if (!hasItems)
                {
                    menu.Clear();
                }

                Pixel pixel = new(x, y);
                var plot = PlotMenuOperations.PlotForMenu(control, menu.ContextMenuItems.Count, pixel);
                menu.ShowContextMenu(pixel);
                var expected = hasItems && control.Multiplot.GetPlotAtPixel(pixel) is not null;
                if (plot is null)
                {
                    return !expected;
                }

                var placed = WpfPlotMenu.PlaceAtPointer(menu.GetContextMenu(plot), control);
                return expected && ReferenceEquals(placed.PlacementTarget, control) && placed.Placement == PlacementMode.MousePoint;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a menu opens over the middle of a drawn plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowContextMenu_OpensTheMenuOverADrawnPlot()
    {
        var control = new PlotControl();
        bool isPlaced;
        string? opened;

        // A menu placed on a control opens only once that control is in a shown window.
        Window window = new() { Content = control, Width = Size, Height = Size };
        window.Show();
        try
        {
            control.Dispatcher.Invoke(static () => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            Draw(control);
            WpfPlotMenu menu = new(control);
            const float Middle = Size / 2F;
            Pixel pixel = new(Middle, Middle);
            menu.ShowContextMenu(pixel);
            var shown = OpenMenu();
            var header = (shown?.Items[0] as MenuItem)?.Header as string;
            var isOverControl = shown is not null && ReferenceEquals(shown.PlacementTarget, control);
            if (shown is not null)
            {
                shown.IsOpen = false;
            }

            (isPlaced, opened) = new IsOverControlAndHeader(isOverControl, header);
        }
        finally
        {
            window.Close();
        }

        using (Assert.Multiple())
        {
            await Assert.That(isPlaced).IsTrue();
            await Assert.That(opened).IsEqualTo(DefaultLabels[0]);
        }
    }

    /// <summary>Checks autoscaling brings every point into view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Autoscale_ShowsEveryPoint()
    {
        var done = await ChartGen.Holds(
            ChartGen.Values,
            static values =>
            {
                var control = new PlotControl();
                _ = control.Plot.Add.Scatter(ChartGen.Positions(values.Length), values);
                WpfPlotMenu menu = new(control);
                control.Plot.Axes.SetLimits(Size, Outside, Size, Outside);
                menu.Autoscale(control.Plot);
                var limits = control.Plot.Axes.GetLimits();
                var isShown = limits.Left <= 0 && limits.Right >= values.Length - 1;
                foreach (var value in values)
                {
                    isShown = isShown && limits.Bottom <= value && limits.Top >= value;
                }

                return isShown;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the copied image has the size the plot was last drawn at.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyImageToClipboard_UsesTheDrawnSize()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[Smallest, Size], Gen.Int[Smallest, Size], Drawn.Of),
            static input =>
            {
                var (width, height) = input;
                var control = new PlotControl();
                _ = control.Plot.GetImage(width, height);
                WpfPlotMenu.CopyImageToClipboard(control.Plot);
                var copied = ReadCopiedImage();
                return copied is not null && copied.PixelWidth == width && copied.PixelHeight == height;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the sizes for which one read of the clipboard once gave nothing.</summary>
    /// <param name="width">The drawn width.</param>
    /// <param name="height">The drawn height.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(107, 174)]
    [Arguments(243, 101)]
    public async Task CopyImageToClipboard_GivesAnImageOfTheDrawnSize(int width, int height)
    {
        var control = new PlotControl();
        _ = control.Plot.GetImage(width, height);
        WpfPlotMenu.CopyImageToClipboard(control.Plot);
        var image = ReadCopiedImage();

        var copied = new FoundWidthAndHeight(image is not null, image?.PixelWidth, image?.PixelHeight);

        await Assert.That(copied.Found).IsTrue().Because("the image was just copied");
        await Assert.That(copied.Width).IsEqualTo(width);
        await Assert.That(copied.Height).IsEqualTo(height);
    }

    /// <summary>Checks copying a plot that was never drawn does not throw, and saving it reports why it cannot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NeverDrawnPlot_IsNeitherCopiedNorSaved()
    {
        var control = new PlotControl();
        WpfPlotMenu.CopyImageToClipboard(control.Plot);

        var message = PlotMenuOperations.SaveImage(control.Plot, ImageName);

        await Assert.That(message).IsEqualTo("Image save failed: the plot has not been drawn yet");
    }

    /// <summary>Checks a clipboard that another program holds is reported, and other faults are not hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryWriteClipboard_ReportsARefusalOnly()
    {
        var refused = WpfPlotMenu.TryWriteClipboard(static _ => Marshal.ThrowExceptionForHR(CannotOpenClipboard), 0);
        var written = WpfPlotMenu.TryWriteClipboard(static _ => { }, 0);

        await Assert.That(refused).IsFalse();
        await Assert.That(written).IsTrue();
        await Assert.That(static () => WpfPlotMenu.TryWriteClipboard(static _ => throw new InvalidOperationException(), 0))
            .Throws<InvalidOperationException>();
    }

    /// <summary>Checks the window opened from the menu is closed again and the plot returns to its control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenInNewWindow_GivesThePlotBack()
    {
        var control = new PlotControl();
        WpfPlotMenu menu = new(control);
        var shown = ModalWindows.CloseWhenShown(() => menu.OpenInNewWindow(control.Plot));

        var done = shown.Title == "Interactive Plot" && ReferenceEquals(control.Plot.PlotControl, control);

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the chosen file is offered the default name, and is saved or explained.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveChosenImage_SavesOrExplains()
    {
        var directory = Directory.CreateTempSubdirectory("crisscross-plot");
        try
        {
            var done = await ChartGen.Holds(
                Gen.Select(ChartGen.Name, Gen.Enum<Choice>(), Drawn.Of),
                input =>
                {
                    var (name, choice) = input;
                    var control = new PlotControl();
                    _ = control.Plot.GetImage(Size, Size);
                    WpfPlotMenu menu = new(control) { DefaultSaveImageFilename = name };
                    var path = choice switch
                    {
                        Choice.Cancel => null,
                        Choice.Known => Path.Combine(directory.FullName, ImageName),
                        Choice.Unknown => Path.Combine(directory.FullName, "plot.unknown"),
                        _ => Path.Combine(directory.FullName, "none", ImageName),
                    };
                    File.Delete(Path.Combine(directory.FullName, ImageName));
                    string? offered = null;
                    string? error = null;
                    WpfPlotMenu.SaveChosenImage(
                        control.Plot,
                        menu.DefaultSaveImageFilename,
                        fileName =>
                        {
                            offered = fileName;
                            return path;
                        },
                        message => error = message);
                    var isExplained = choice switch
                    {
                        Choice.Cancel or Choice.Known => error is null,
                        Choice.Unknown => error == "Unsupported image file format",
                        _ => error?.StartsWith("Image save failed: ", StringComparison.Ordinal) == true,
                    };
                    return offered == name && isExplained && File.Exists(Path.Combine(directory.FullName, ImageName)) == (choice == Choice.Known);
                });

            await Assert.That(done).IsTrue();
        }
        finally
        {
            directory.Delete(true);
        }
    }

    /// <summary>Checks the save dialog offers the name, and only an accepted name is chosen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveDialog_OffersTheNameAndReadsTheChoice()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.OneOf(Gen.Const(string.Empty), ChartGen.Name), Gen.OneOf<bool?>(null, false, true), Drawn.Of),
            static input =>
            {
                var (name, result) = input;
                var dialog = WpfPlotMenu.CreateSaveDialog(name);
                var expected = result == true && name.Length > 0 ? name : null;
                return dialog.FileName == name
                    && dialog.Filter.Contains("*.png", StringComparison.Ordinal)
                    && WpfPlotMenu.ChosenPath(result, name) == expected;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Makes a plot control and draws it, which records where its plot is.</summary>
    /// <returns>The control.</returns>
    private static PlotControl DrawnControl()
    {
        var control = new PlotControl();
        Draw(control);
        return control;
    }

    /// <summary>Draws the plots of a control at the size of a test.</summary>
    /// <param name="control">The control.</param>
    private static void Draw(PlotControl control)
    {
        using var surface = SkiaSharp.SKSurface.Create(new SkiaSharp.SKImageInfo(Size, Size));
        WpfPlotOperations.Paint(control.Multiplot, surface.Canvas);
    }

    /// <summary>Finds the context menu that is open.</summary>
    /// <returns>The menu, or null if none is.</returns>
    private static ContextMenu? OpenMenu()
    {
        foreach (PresentationSource source in PresentationSource.CurrentSources)
        {
            if (source.CheckAccess() && source.RootVisual is { } root && FindMenu(root) is { IsOpen: true } menu)
            {
                return menu;
            }
        }

        return null;
    }

    /// <summary>Finds a context menu in a part of a visual tree.</summary>
    /// <param name="part">The part.</param>
    /// <returns>The menu, or null.</returns>
    private static ContextMenu? FindMenu(DependencyObject part)
    {
        if (part is ContextMenu menu)
        {
            return menu;
        }

        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(part); i++)
        {
            if (FindMenu(System.Windows.Media.VisualTreeHelper.GetChild(part, i)) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>Checks a list of items is the default list.</summary>
    /// <param name="items">The items.</param>
    /// <returns>True if the labels match in order and each has an action.</returns>
    private static bool HasDefaults(IReadOnlyList<ContextMenuItem> items)
    {
        var isSame = items.Count == DefaultLabels.Length;
        for (var i = 0; isSame && i < DefaultLabels.Length; i++)
        {
            isSame = items[i].Label == DefaultLabels[i] && items[i].OnInvoke is not null;
        }

        return isSame;
    }

    /// <summary>Reads the image on the clipboard. Other programs open the clipboard after a change, and a read then gives nothing.</summary>
    /// <returns>The image, or null if no read found one.</returns>
    private static System.Windows.Media.Imaging.BitmapSource? ReadCopiedImage()
    {
        var image = Clipboard.GetImage();
        for (var read = 1; read < ClipboardReads && image is null; read++)
        {
            image = Clipboard.GetImage();
        }

        return image;
    }
}
