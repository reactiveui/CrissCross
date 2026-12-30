// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Xml.Linq;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the pictures a plot saves, by reading them back.</summary>
public static class PlotImageCases
{
    /// <summary>The width of each picture. It differs from the height, so that mixing them up shows.</summary>
    internal const int Width = 120;

    /// <summary>The height of each picture.</summary>
    internal const int Height = 80;

    /// <summary>The quality of compressed pictures.</summary>
    internal const int Quality = 60;

    /// <summary>Gets every way to save a picture, by the file extension it needs.</summary>
    internal static Dictionary<string, Func<Plot, string, SavedImageInfo>> Saves { get; } = new(StringComparer.Ordinal)
    {
        [".png"] = static (plot, path) => plot.SavePng(path, Width, Height),
        [".jpg"] = static (plot, path) => plot.SaveJpeg(path, Width, Height, Quality),
        [".bmp"] = static (plot, path) => plot.SaveBmp(path, Width, Height),
        [".webp"] = static (plot, path) => plot.SaveWebp(path, Width, Height, Quality),
        [".svg"] = static (plot, path) => plot.SaveSvg(path, Width, Height),
    };

    /// <summary>Gets each file extension.</summary>
    /// <returns>The extensions.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetExtensions() => [.. Saves.Keys];

    /// <summary>Reads the size of a saved picture.</summary>
    /// <param name="path">The path of the file.</param>
    /// <returns>The width and height.</returns>
    internal static async Task<Drawn<int, int>> ReadSize(string path)
    {
        if (!path.EndsWith(".svg", StringComparison.Ordinal))
        {
            using var picture = SKBitmap.Decode(await File.ReadAllBytesAsync(path));
            return new(picture.Width, picture.Height);
        }

        var root = XDocument.Parse(await File.ReadAllTextAsync(path)).Root!;
        return new((int)root.Attribute("width")!, (int)root.Attribute("height")!);
    }
}
