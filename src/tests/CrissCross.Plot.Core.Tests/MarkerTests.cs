// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.ShapeCatalogueCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Marker</c>.</summary>
public sealed class MarkerTests
{
    /// <summary>Checks a web page can hold the picture as text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Html_HoldsThePicture()
    {
        const string Marker = "base64,";
        const string ClassName = "chart";
        using var plot = new Plot();

        var html = plot.GetPngHtml(PlotImageCases.Width, PlotImageCases.Height, ClassName);
        var start = html.IndexOf(Marker, StringComparison.Ordinal) + Marker.Length;
        var length = html.AsSpan(start).IndexOfAny('\'', '"');
        using var picture = SKBitmap.Decode(Convert.FromBase64String(html[start..(start + length)]));

        await Assert.That(Drawn.Of(picture.Width, picture.Height)).IsEqualTo(Drawn.Of(PlotImageCases.Width, PlotImageCases.Height));
        await Assert.That(html).Contains(ClassName);
        await Assert.That(plot.GetSvgHtml(PlotImageCases.Width, PlotImageCases.Height)).IsEqualTo(plot.GetSvgXml(PlotImageCases.Width, PlotImageCases.Height));
    }

    /// <summary>Checks a marker is hit on it and near it, and not far from it, at more than one scale.</summary>
    /// <param name="scale">The plot's scale.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1)]
    [Arguments(PlottableDecoratorCases.Scale)]
    public async Task IsHit_FindsDrawnPixels(double scale)
    {
        using var plot = new Plot { ScaleFactor = scale };
        HittablePlottableDecorator decorator = new(new Marker { X = 0, Y = 0, Shape = MarkerShape.FilledCircle, Size = PlottableDecoratorCases.MarkerSize, Color = Colors.Red });
        await Assert.That(decorator.IsHit(Pixel.Zero, PlottableDecoratorCases.MarkerSize)).IsFalse();
        plot.PlottableList.Add(decorator);
        plot.Axes.SetLimits(-1, 1, -1, 1);
        plot.RenderInMemory(PlottableDecoratorCases.Size, PlottableDecoratorCases.Size);
        var center = decorator.Axes.GetPixel(Coordinates.Origin) * (float)scale;
        var outside = center.MovedRight(((float)scale * PlottableDecoratorCases.MarkerSize / (float)PlottableDecoratorCases.Scale) + PlottableDecoratorCases.Reach - 1);

        await Assert.That(decorator.IsHit(center, 1)).IsTrue();
        await Assert.That(decorator.IsHit(outside, PlottableDecoratorCases.Reach)).IsTrue();
        await Assert.That(decorator.IsHit(outside, PlottableDecoratorCases.Distance)).IsFalse();
        await Assert.That(decorator.IsHit(center, 0)).IsFalse();
        await Assert.That(decorator.IsHit(new(-PlottableDecoratorCases.Size, -PlottableDecoratorCases.Size), 1)).IsFalse();
        decorator.IsVisible = false;
        await Assert.That(decorator.IsHit(center, 1)).IsFalse();
        decorator.IsVisible = true;
        decorator.Dispose();
        await Assert.That(decorator.IsHit(center, 1)).IsFalse();
        plot.RenderInMemory(PlottableDecoratorCases.Size, PlottableDecoratorCases.Size);
        await Assert.That(decorator.IsHit(center, 1)).IsFalse();
        await Assert.That(decorator.GetAxisLimits()).IsEqualTo(decorator.Source.GetAxisLimits());
        await Assert.That(decorator.LegendItems).IsNotNull();
    }

    /// <summary>Checks each marker shape draws its own picture, and that none draws nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markers_DrawTheirOwnShapes()
    {
        var pictures = new Dictionary<string, MarkerShape>(StringComparer.Ordinal);
        var repeated = new List<string>();
        foreach (var shape in Enum.GetValues<MarkerShape>())
        {
            var picture = Convert.ToHexString(DrawMarker(shape, ShapeCatalogueCases.Middle, ShapeCatalogueCases.Middle));
            if (!pictures.TryAdd(picture, shape))
            {
                repeated.Add($"{shape} looks like {pictures[picture]}");
            }
        }

        var blank = Convert.ToHexString(ShapeCatalogueCases.Draw(static (_, _) => { }));

        await Assert.That(repeated).IsEmpty();
        await Assert.That(pictures[blank]).IsEqualTo(MarkerShape.None);
    }
}
