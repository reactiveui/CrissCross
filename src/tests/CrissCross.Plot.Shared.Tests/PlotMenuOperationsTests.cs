// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using SkiaSharp;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="PlotMenuOperations"/>.</summary>
public sealed class PlotMenuOperationsTests
{
    /// <summary>The width the plot is drawn at.</summary>
    private const int Width = 320;

    /// <summary>The height the plot is drawn at.</summary>
    private const int Height = 240;

    /// <summary>The name of the picture that is saved.</summary>
    private const string PictureName = "plot.png";

    /// <summary>The number of entries after one item and one separator are added.</summary>
    private const int AddedItems = 2;

    /// <summary>The label of an added menu item.</summary>
    private const string Label = "Export";

    /// <summary>A pointer position on the plot.</summary>
    private static readonly Pixel Pointer = new(100F, 100F);

    /// <summary>Verifies that a menu with items acts on the plot under the pointer, and an empty menu on none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlotForMenu_NeedsItems()
    {
        using var control = new RecordingPlotControl();
        using var surface = SKSurface.Create(new SKImageInfo(Width, Height));

        // A plot is found at a pixel only once its control has laid it out.
        control.Multiplot.Render(surface.Canvas, new(0, Width, Height, 0));

        var withItems = PlotMenuOperations.PlotForMenu(control, 1, Pointer);
        var withoutItems = PlotMenuOperations.PlotForMenu(control, 0, Pointer);

        await Assert.That(withItems).IsSameReferenceAs(control.Plot);
        await Assert.That(withoutItems).IsNull();
    }

    /// <summary>Verifies that a drawn plot is saved, and that each reason it cannot be saved is reported as text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveImage_SavesOrSaysWhyNot()
    {
        var folder = Directory.CreateTempSubdirectory("plot-menu-operations");
        try
        {
            using var notDrawn = new PlotModel();
            using var drawn = new PlotModel();
            drawn.RenderInMemory(Width, Height);
            var path = Path.Combine(folder.FullName, PictureName);

            var notDrawnError = PlotMenuOperations.SaveImage(notDrawn, path);
            var formatError = PlotMenuOperations.SaveImage(drawn, Path.Combine(folder.FullName, "plot.unknown"));
            var folderError = PlotMenuOperations.SaveImage(drawn, Path.Combine(folder.FullName, "missing", PictureName));
            var saved = PlotMenuOperations.SaveImage(drawn, path);

            await Assert.That(notDrawnError).IsEqualTo(DrawnPlotSize.NotDrawnSaveError);
            await Assert.That(formatError).IsEqualTo(PlotMenuOperations.UnsupportedFormatError);
            await Assert.That(folderError).IsNotNull();
            await Assert.That(folderError!).StartsWith("Image save failed: ");
            await Assert.That(saved).IsNull();
            await Assert.That(new FileInfo(path).Length).IsGreaterThan(0);
        }
        finally
        {
            folder.Delete(true);
        }
    }

    /// <summary>Verifies which exceptions count as a failed save, and that a fault of the program does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSaveFailure_IsTrueForFileAndFormatErrors()
    {
        await Assert.That(PlotMenuOperations.IsSaveFailure(new IOException())).IsTrue();
        await Assert.That(PlotMenuOperations.IsSaveFailure(new UnauthorizedAccessException())).IsTrue();
        await Assert.That(PlotMenuOperations.IsSaveFailure(new NotSupportedException())).IsTrue();
        await Assert.That(PlotMenuOperations.IsSaveFailure(new InvalidOperationException())).IsFalse();
    }

    /// <summary>Verifies that the axes are fitted to the data, and that a missing plot is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Autoscale_FitsTheAxesToTheData()
    {
        const double Far = 1_000;
        double[] across = [0, 1];
        double[] up = [0, 1];
        using var control = new RecordingPlotControl();
        _ = control.Plot.Add.Scatter(across, up);
        control.Plot.Axes.SetLimits(Far, Far + 1, Far, Far + 1);

        PlotMenuOperations.Autoscale(control, control.Plot);
        var limits = control.Plot.Axes.GetLimits();

        await Assert.That(limits.Left).IsLessThan(Far);
        await Assert.That(limits.Bottom).IsLessThan(Far);
        await Assert.That(() => PlotMenuOperations.Autoscale(control, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that items and separators are added in order, and that a reset puts the starting items back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_AreAddedAndReset()
    {
        List<ContextMenuItem> items = [];
        var invoked = 0;
        ContextMenuItem start = new() { Label = "Start" };

        PlotMenuOperations.Add(items, Label, _ => invoked++);
        PlotMenuOperations.AddSeparator(items);
        using var plot = new PlotModel();
        items[0].OnInvoke(plot);
        var added = items.Count;
        var firstLabel = items[0].Label;
        var secondIsSeparator = items[1].IsSeparator;
        PlotMenuOperations.Reset(items, [start]);

        await Assert.That(added).IsEqualTo(AddedItems);
        await Assert.That(firstLabel).IsEqualTo(Label);
        await Assert.That(secondIsSeparator).IsTrue();
        await Assert.That(invoked).IsEqualTo(1);
        await Assert.That(items.Count).IsEqualTo(1);
        await Assert.That(items[0].Label).IsEqualTo(start.Label);
        await Assert.That(() => PlotMenuOperations.Add(items, Label, null!)).Throws<ArgumentNullException>();
    }
}
