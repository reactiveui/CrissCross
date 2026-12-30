// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>Finds whether a plot item drew anything near a pixel, by drawing the pixels in reach again.</summary>
public static class PlottableHitTesting
{
    /// <summary>The bytes of one pixel.</summary>
    private const int BytesPerPixel = 4;

    /// <summary>The place of the opacity in the bytes of a pixel.</summary>
    private const int AlphaOffset = 3;

    /// <summary>Checks whether a plot item drew anything near a pixel.</summary>
    /// <param name="source">The plot item.</param>
    /// <param name="lastRender">The render to repeat, or null when there has been none.</param>
    /// <param name="pixel">The pixel.</param>
    /// <param name="radius">How near counts, in pixels.</param>
    /// <returns>Whether it is hit.</returns>
    public static bool IsHit(IPlottable source, RenderPack? lastRender, Pixel pixel, float radius)
    {
        ArgumentExceptionHelper.ThrowIfNull(source);
        if (lastRender is null || !source.IsVisible)
        {
            return false;
        }

        var area = new PixelRect(pixel, radius).Intersect(lastRender.FigureRect);
        if (!area.HasArea)
        {
            return false;
        }

        // Only the pixels in reach are drawn, so a test costs the same on a figure of any size.
        var left = (int)Math.Floor(area.Left);
        var top = (int)Math.Floor(area.Top);
        using SKBitmap bitmap = new((int)Math.Ceiling(area.Right) - left, (int)Math.Ceiling(area.Bottom) - top, SKColorType.Rgba8888, SKAlphaType.Premul);
        using SKCanvas canvas = new(bitmap);
        canvas.Clear(SKColors.Transparent);
        canvas.Translate(-left, -top);
        canvas.Scale(lastRender.Plot.ScaleFactorF);
        using var pack = lastRender.CopyTo(canvas);
        pack.CanvasState.Save();
        pack.CanvasState.Clip(pack.DataRect);
        source.Render(pack);
        pack.CanvasState.Restore();
        canvas.Flush();
        return HasContent(bitmap, new(pixel.X - left, pixel.Y - top), radius);
    }

    /// <summary>Checks whether any pixel that was drawn lies within a distance of a point.</summary>
    /// <param name="bitmap">The drawn pixels.</param>
    /// <param name="center">The point.</param>
    /// <param name="radius">The distance.</param>
    /// <returns>Whether one does.</returns>
    private static bool HasContent(SKBitmap bitmap, Pixel center, float radius)
    {
        var bytes = bitmap.GetPixelSpan();
        for (var row = 0; row < bitmap.Height; row++)
        {
            for (var column = 0; column < bitmap.Width; column++)
            {
                if (bytes[(row * bitmap.RowBytes) + (column * BytesPerPixel) + AlphaOffset] == 0)
                {
                    continue;
                }

                Pixel nearest = new(NumericConversion.Clamp(center.X, column, column + 1F), NumericConversion.Clamp(center.Y, row, row + 1F));
                if (nearest.DistanceFrom(center) <= radius)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
