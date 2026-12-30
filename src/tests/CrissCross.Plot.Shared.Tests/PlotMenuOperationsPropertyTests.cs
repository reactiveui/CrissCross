// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using SkiaSharp;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the rules of <see cref="PlotMenuOperations"/> over generated input.</summary>
public sealed class PlotMenuOperationsPropertyTests
{
    /// <summary>The width the plot is drawn at.</summary>
    private const int Width = 320;

    /// <summary>The height the plot is drawn at.</summary>
    private const int Height = 240;

    /// <summary>The most entries a generated menu holds.</summary>
    private const int MostItems = 12;

    /// <summary>The largest number put in a generated file type.</summary>
    private const int MostFileTypes = 9_999;

    /// <summary>The number of inputs tried.</summary>
    private const int Iterations = 200;

    /// <summary>The entry that stands for a separator.</summary>
    private const int Separator = -1;

    /// <summary>A pointer position on the plot.</summary>
    private static readonly Pixel Pointer = new(100F, 100F);

    /// <summary>The labels a generated menu item can have.</summary>
    private static readonly string[] Labels = ["Copy", "Save", "Open", "Reset"];

    /// <summary>Checks that a menu of any length acts on the plot under the pointer, and only an empty one on none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlotForMenu_GivesThePlotOnlyToAMenuWithItems()
    {
        using var control = new RecordingPlotControl();
        using var surface = SKSurface.Create(new SKImageInfo(Width, Height));

        // A plot is found at a pixel only once its control has laid it out.
        control.Multiplot.Render(surface.Canvas, new(0, Width, Height, 0));
        var shown = control.Plot;
        var tried = 0;

        Gen.Int[0, MostItems].Sample(
            count =>
            {
                tried++;
                var plot = PlotMenuOperations.PlotForMenu(control, count, Pointer);
                return count == 0 ? plot is null : ReferenceEquals(plot, shown);
            },
            iter: Iterations,
            threads: 1);

        await Assert.That(tried).IsGreaterThanOrEqualTo(Iterations);
    }

    /// <summary>Checks that items and separators stay in the order they were added, and that a reset leaves only the starting items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_KeepTheirOrderUntilTheyAreReset()
    {
        var tried = 0;

        Gen.Int[Separator, Labels.Length - 1].Array[0, MostItems].Sample(
            entries =>
            {
                _ = Interlocked.Increment(ref tried);
                List<ContextMenuItem> items = [];
                foreach (var entry in entries)
                {
                    if (entry == Separator)
                    {
                        PlotMenuOperations.AddSeparator(items);
                        continue;
                    }

                    PlotMenuOperations.Add(items, Labels[entry], static _ => { });
                }

                var inOrder = items.Count == entries.Length;
                for (var index = 0; inOrder && index < entries.Length; index++)
                {
                    inOrder = entries[index] == Separator
                        ? items[index].IsSeparator
                        : !items[index].IsSeparator && items[index].Label == Labels[entries[index]];
                }

                PlotMenuOperations.Reset(items, [new() { Label = Labels[0] }]);
                return inOrder && items.Count == 1 && items[0].Label == Labels[0];
            },
            iter: Iterations);

        await Assert.That(tried).IsGreaterThanOrEqualTo(Iterations);
    }

    /// <summary>Checks that a file type that is no picture format is refused by name, whatever it is called.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveImage_RefusesAnyUnknownFileType()
    {
        using var drawn = new PlotModel();
        drawn.RenderInMemory(Width, Height);
        var tried = 0;

        Gen.Int[0, MostFileTypes].Sample(
            number =>
            {
                tried++;
                var name = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"plot.u{number}");
                return PlotMenuOperations.SaveImage(drawn, name) == PlotMenuOperations.UnsupportedFormatError;
            },
            iter: Iterations,
            threads: 1);

        await Assert.That(tried).IsGreaterThanOrEqualTo(Iterations);
    }
}
