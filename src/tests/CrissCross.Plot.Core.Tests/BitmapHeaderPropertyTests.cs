// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.IO;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.DrawingPrimitiveCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>BitmapHeader</c>.</summary>
public sealed partial class BitmapHeaderPropertyTests
{
    /// <summary>Checks the header of a bitmap file states what the fields of the header state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BitmapHeader_DescribesTheFile()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Corner], Gen.Int[1, Corner], Drawn.Of), static input =>
        {
            var (width, height) = input;
            BitmapHeader header = new(width, height);
            using Image image = new(width, height);
            var file = image.GetImageBytes(ImageFormat.Bmp);
            return HeaderMatches(header, file)
                && header.Width == width && Math.Abs(header.Height) == height
                && header.Size == file.Length && header.PixelSize is var pixels && (pixels == 0 || pixels == file.Length - BitmapHeader.FileHeaderSize)
                && header.CompressionMethod == 0 && header.HorizontalResolution >= 0 && header.VerticalResolution >= 0
                && header.ColorsInPalette == 0 && header.ImportantColors == 0 && header.Reserved1 == 0 && header.Reserved2 == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the rest of the small either-or choices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallChoices_GoBothWays()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, OptionCases.Most], Gen.Enum<FontWeight>(), Drawn.Of), static input =>
        {
            var (size, weight) = input;
            PixelRangeX range = new(size, size + size);
            FillStyle hatched = new() { Color = Colors.Transparent, Hatch = new Hatches.Striped(), HatchColor = Colors.Red };
            BitmapHeader header = new(size, size);
            BitmapHeader twin = new(size, size);

            // The same size on disk, with the rows the other way up.
            BitmapHeader tall = new(size, -size);
            var same = header.Equals(twin);
            var taller = header.Equals(tall);
            using var maskBlack = Drawing.GetMaskColorFilter(Colors.White);
            SvgImage drawing = new(size, size);
            drawing.Dispose();
            RandomDataGenerator random = new(size);
            var filled = hatched.HasValue && range.Contains(size) && !range.Contains(size - 1) && !range.Contains(size + size + 1);
            return filled && same && !taller && maskBlack is not null && Math.Abs(random.RandomNonZeroNumber(0)) > 0 && Enum.IsDefined(weight.ToSKFontStyleWeight());
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
