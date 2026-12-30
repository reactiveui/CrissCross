// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemoryLimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks pictures keep their pixels when they are made, saved, loaded and resized.</summary>
public sealed partial class ImagePropertyTests
{
    /// <summary>The largest side of a picture.</summary>
    private const int MaximumSide = 12;

    /// <summary>Makes opaque colors.</summary>
    private static readonly Gen<Color> _colors = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (red, green, blue) => new Color(red, green, blue));

    /// <summary>Makes pictures.</summary>
    private static readonly Gen<RectangularGrid<Color>> _pictures =
        from height in Gen.Int[1, MaximumSide]
        from width in Gen.Int[1, MaximumSide]
        from colors in _colors.Array[height * width]
        select ToGrid(colors, height, width);

    /// <summary>Checks the pixels put into a picture come back out, directly and through each format that loses nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pixels_SurviveARoundTrip()
    {
        ImageFormat[] exactFormats = [ImageFormat.Png, ImageFormat.Bmp, ImageFormat.Webp];
        var checks = PropertyCheck.Holds(_pictures, pixels =>
        {
            using var image = new Image(pixels);
            return HasPixels(image, pixels) && Array.TrueForAll(exactFormats, format =>
            {
                using var loaded = new Image(image.GetImageBytes(format));
                return HasPixels(loaded, pixels);
            });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks any bytes written to a file are what the file then holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Write_KeepsAnyBytes()
    {
        const int Longest = 64;
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            var checks = PropertyCheck.Holds(
                Gen.Byte.Array[0, Longest],
                bytes => Image.Write(path, bytes).FileSize == bytes.Length && File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes));

            await Assert.That(checks).IsGreaterThan(0);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks doubling a picture without smoothing repeats each pixel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scaled_RepeatsPixels()
    {
        const int Twice = 2;
        var checks = PropertyCheck.Holds(_pictures, static pixels =>
        {
            using var image = new Image(pixels);
            using var scaled = image.Scaled(Twice, false);
            var result = scaled.GetArrayRGB();
            var isRepeated = scaled.Width == image.Width * Twice && scaled.Height == image.Height * Twice;
            for (var i = 0; isRepeated && i < scaled.Width * scaled.Height; i++)
            {
                var row = i / scaled.Width;
                var column = i % scaled.Width;
                isRepeated = result[row, column] == pixels[row / Twice, column / Twice];
            }

            using var smooth = image.Scaled(1, Twice);
            return isRepeated && smooth.Size == new PixelSize(image.Width, image.Height * Twice);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks brightening a picture makes its brightest channel full, and leaves a black picture alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Autoscaled_UsesTheFullRange()
    {
        var checks = PropertyCheck.Holds(_pictures, static pixels =>
        {
            using var image = new Image(pixels);
            using var bright = image.GetAutoscaledImage();
            var before = GetBrightest(pixels);
            var after = GetBrightest(bright.GetArrayRGB());
            return after == (before == 0 ? 0 : byte.MaxValue);
        });
        using var black = new Image(new PixelSize(1, 1));
        using var stillBlack = black.GetAutoscaledImage();

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(stillBlack.GetArrayRGB()[0, 0]).IsEqualTo(Colors.Black);
    }

    /// <summary>Checks a saved plot has the colors of the plot, in every format.</summary>
    /// <param name="extension">The file extension.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [Arguments(".png")]
    [Arguments(".bmp")]
    [Arguments(".jpg")]
    [Arguments(".webp")]
    public async Task SavedPlots_KeepTheirColors(string extension)
    {
        const int Side = 40;

        // JPEG is lossy, and its rounding differs between processors.
        const int Dark = 40;
        var path = Path.Combine(Path.GetTempPath(), Path.ChangeExtension(Path.GetRandomFileName(), extension));
        try
        {
            using var plot = new Plot();
            plot.FigureBackground.Color = Colors.Red;
            var info = plot.Save(path, Side, Side);
            using var image = new Image(path);
            var corner = image.GetArrayRGB()[0, 0];

            await Assert.That(corner.Red).IsGreaterThan((byte)(byte.MaxValue - Dark));
            await Assert.That(corner.Blue).IsLessThan((byte)Dark);
            await Assert.That(info.FileSize).IsEqualTo((int)new FileInfo(path).Length);
            await Assert.That(info.Path).IsEqualTo(path);
            await Assert.That(info.ToString()).Contains($"{Side}x{Side}").And.Contains(path);
            var page = SavedImageInfo.GetViewerHtml(info.Path, plot.RenderManager.LastRender.FigureRect, 1);
            await Assert.That(page).Contains($"width=\"{Side}\"").And.Contains("refresh=1000").And.DoesNotContain("{{");
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks an SVG file reports its size in bytes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveSvg_ReportsItsSize()
    {
        const int Side = 200;
        var path = Path.Combine(Path.GetTempPath(), Path.ChangeExtension(Path.GetRandomFileName(), ".svg"));
        try
        {
            using var plot = new Plot();
            plot.Axes.Title.Label.Text = "\u00e9\u00e8";
            var info = plot.Save(path, Side, Side);

            await Assert.That(info.FileSize).IsEqualTo((int)new FileInfo(path).Length);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks data that is not a picture is refused at once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnreadableData_Throws()
    {
        using var image = new Image(1, 1);

        await Assert.That(static () => new Image([1])).Throws<ArgumentException>();
        await Assert.That(static () => new Image(Path.GetRandomFileName())).Throws<FileNotFoundException>();
        await Assert.That(() => image.Save(Path.GetRandomFileName(), ImageFormat.Svg)).Throws<ArgumentException>();
        await Assert.That(() => new ImageDiff(image, new Image(1, 1 + 1))).Throws<InvalidOperationException>();
    }

    /// <summary>Checks each file extension gives its format, whatever its case.</summary>
    /// <param name="filename">The file name.</param>
    /// <param name="format">The format.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a.jpg", ImageFormat.Jpeg)]
    [Arguments("a.JPEG", ImageFormat.Jpeg)]
    [Arguments("a.png", ImageFormat.Png)]
    [Arguments("a.Bmp", ImageFormat.Bmp)]
    [Arguments("a.webp", ImageFormat.Webp)]
    [Arguments("a.svg", ImageFormat.Svg)]
    public async Task FromFilename_FindsTheFormat(string filename, ImageFormat format) => await Assert.That(ImageFormats.FromFilename(filename)).IsEqualTo(format);

    /// <summary>Checks a file name without a known picture extension is refused.</summary>
    /// <param name="filename">The file name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("a")]
    [Arguments("a.txt")]
    public async Task FromFilename_UnknownFormat_Throws(string filename) => await Assert.That(() => ImageFormats.FromFilename(filename)).Throws<ArgumentException>();

    /// <summary>Checks the sample pictures have the asked size and are not blank.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SampleImages_AreNotBlank()
    {
        const int Width = 60;
        const int Height = 50;
        Image[] samples = [SampleImages.ScottPlotLogo(Width, Height), SampleImages.NoiseGrayscale(Width, Height), SampleImages.NoisyText("abc", Width, Height)];
        foreach (var sample in samples)
        {
            using (sample)
            {
                await Assert.That(sample.Size).IsEqualTo(new(Width, Height));
                await Assert.That(new ImageDiff(sample, new Image(Width, Height)).NumberOfDifferentPixels).IsGreaterThan(0);
            }
        }

        using var logo = SampleImages.ScottPlotLogo();
        using var wide = SampleImages.ScottPlotLogo(Width);
        using var painting = SampleImages.MonaLisa();
        await Assert.That(logo.Height).IsEqualTo(wide.Height);
        await Assert.That(painting.Height).IsEqualTo(SampleData.MonaLisa().GetLength(0));
    }

    /// <summary>Checks an image names its pixel layout.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Images_NameTheirPixels()
    {
        var layouts = Gen.Select(Gen.Int[0, 2], Gen.Int[0, 2], Gen.Int[1, DataHelperCases.Maximum], Gen.Int[1, DataHelperCases.Maximum], Drawn.Of);
        var checks = PropertyCheck.Holds(layouts, static input =>
        {
            var (color, alpha, width, height) = input;
            var (stored, format) = color switch
            {
                0 => Drawn.Of(SKColorType.Bgra8888, PixelFormat.Bgra8888),
                1 => Drawn.Of(SKColorType.Rgba8888, PixelFormat.Rgba8888),
                _ => Drawn.Of(SKColorType.Gray8, PixelFormat.Unknown),
            };
            var (kept, named) = alpha switch
            {
                0 => Drawn.Of(SKAlphaType.Premul, AlphaType.Premultiplied),
                1 => Drawn.Of(SKAlphaType.Unpremul, AlphaType.Unpremultiplied),
                _ => Drawn.Of(SKAlphaType.Opaque, AlphaType.Opaque),
            };

            using var bitmap = new SKBitmap(new SKImageInfo(width, height, stored, kept));
            bitmap.Erase(SKColors.White);
            using var image = new Image(bitmap);

            // A grey picture has no alpha channel, so it is always opaque.
            return image.PixelFormat == format && image.AlphaType == (stored == SKColorType.Gray8 ? AlphaType.Opaque : named);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an image of any size is either small enough to make or refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Images_AreRefusedWhenTooLarge()
    {
        var sides = Gen.OneOf(
            Gen.Select(Gen.Int[1, SmallSide], Gen.Int[1, SmallSide], Drawn.Of),
            Gen.Select(Gen.Int[MemoryLimitCases.HugeSide, int.MaxValue], Gen.Int[MemoryLimitCases.HugeSide, int.MaxValue], Drawn.Of));
        var checks = PropertyCheck.Holds(sides, static input =>
        {
            var (width, height) = input;
            var fits = (long)width * height <= MemoryLimitCases.SampleDefaults.MaximumImagePixels;
            return fits
                ? MakesImage(width, height)
                : MemoryLimitCases.Refuses(() => MakesImage(width, height)) && MemoryLimitCases.Refuses(() => RendersPlot(width, height))
                    && MemoryLimitCases.Refuses(() => CreatesSurface(width, height));
        });
        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new Multiplot().Render(int.MaxValue, int.MaxValue)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks a small file that claims a huge picture is refused before it is unpacked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pictures_ClaimingTooManyPixels_AreRefused()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[MemoryLimitCases.HugeSide, 60_000], Gen.Int[MemoryLimitCases.HugeSide, 60_000], Drawn.Of), static input =>
        {
            var file = PictureHeader(input.First, input.Second);
            return MemoryLimitCases.Refuses(() =>
            {
                using var image = new Image(file);
                return image.Width > 0;
            });
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks pictures are made, saved in every format and read back at their size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pictures_SaveAndReadBack()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, SharedUtilityMemberCases.Most], Gen.Int[1, SharedUtilityMemberCases.Most], Drawn.Of), static input =>
        {
            var (width, height) = input;
            var folder = Directory.CreateTempSubdirectory();
            using var surface = Drawing.CreateSurface(width, height);
            using Image shot = new(surface);
            using SKBitmap bitmap = new(width, height);
            using Image copy = new(bitmap);
            var stem = Path.Combine(folder.FullName, "picture");
            _ = shot.SavePng($"{stem}.png");
            _ = shot.SaveJpeg($"{stem}.jpg", SharedUtilityMemberCases.Side);
            _ = shot.SaveBmp($"{stem}.bmp");
            _ = shot.SaveWebp($"{stem}.webp", SharedUtilityMemberCases.Side);
            _ = shot.Save($"{stem}.any", ImageFormat.Png, SharedUtilityMemberCases.Side);
            using Image read = new($"{stem}.png");
            using var resized = shot.Resized(width + 1, height + 1, false);
            using SKBitmap target = new(SharedUtilityMemberCases.Side, SharedUtilityMemberCases.Side);
            using SKCanvas canvas = new(target);
            using var paint = Paint.NewDisposablePaint();
            shot.Render(canvas, new(0, SharedUtilityMemberCases.Side, SharedUtilityMemberCases.Side, 0), paint, true);
            var ok = read.Width == width && copy.Height == height && resized.Width == width + 1 && resized.Height == height + 1
                && shot.PixelFormat != default(PixelFormat) && shot.AlphaType != default(AlphaType)
                && Directory.GetFiles(folder.FullName).Length == 5;
            folder.Delete(true);
            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Puts pixels into a grid.</summary>
    /// <param name="colors">The colors, row by row.</param>
    /// <param name="height">The number of rows.</param>
    /// <param name="width">The number of columns.</param>
    /// <returns>The grid.</returns>
    private static RectangularGrid<Color> ToGrid(Color[] colors, int height, int width)
    {
        var grid = new RectangularGrid<Color>(height, width);
        for (var i = 0; i < colors.Length; i++)
        {
            grid[i / width, i % width] = colors[i];
        }

        return grid;
    }

    /// <summary>Checks the pixels of a picture.</summary>
    /// <param name="image">The picture.</param>
    /// <param name="pixels">The pixels wanted.</param>
    /// <returns>Whether they match.</returns>
    private static bool HasPixels(Image image, RectangularGrid<Color> pixels)
    {
        var actual = image.GetArrayRGB();
        var matches = image.Width == pixels.GetLength(1) && image.Height == pixels.GetLength(0);
        for (var i = 0; matches && i < image.Width * image.Height; i++)
        {
            matches = actual[i / image.Width, i % image.Width] == pixels[i / image.Width, i % image.Width];
        }

        return matches;
    }

    /// <summary>Finds the brightest channel of any pixel.</summary>
    /// <param name="pixels">The pixels.</param>
    /// <returns>The value.</returns>
    private static byte GetBrightest(RectangularGrid<Color> pixels)
    {
        byte brightest = 0;
        for (var i = 0; i < pixels.GetLength(0) * pixels.GetLength(1); i++)
        {
            var color = pixels[i / pixels.GetLength(1), i % pixels.GetLength(1)];
            brightest = Math.Max(brightest, Math.Max(color.Red, Math.Max(color.Green, color.Blue)));
        }

        return brightest;
    }
}
