// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks writing an encoded image.</summary>
public sealed class ImageTests
{
    /// <summary>Checks the bytes reach the file and the answer describes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Write_SavesTheBytesAndDescribesTheFile()
    {
        byte[] bytes = [1, 2, 3];
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            var saved = Image.Write(path, bytes);

            await Assert.That(saved.Path).IsEqualTo(path);
            await Assert.That(saved.FileSize).IsEqualTo(bytes.Length);
            await Assert.That(await File.ReadAllBytesAsync(path)).IsEquivalentTo(bytes);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks only a failed copy of pixels throws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequireSuccess_ThrowsOnlyForAFailedCopy()
    {
        await Assert.That(static () => Image.RequireSuccess(true)).ThrowsNothing();
        await Assert.That(static () => Image.RequireSuccess(false)).ThrowsExactly<InvalidOperationException>();
    }

    /// <summary>Checks pictures are saved and scaled with the default quality.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Images_ShortFormsFillInTheQuality()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            using var plot = new Plot();
            var image = plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size);
            var jpeg = image.SaveJpeg(Path.Combine(folder.FullName, "a.jpg"));
            var webp = image.SaveWebp(Path.Combine(folder.FullName, "a.webp"));
            var png = image.Save(Path.Combine(folder.FullName, "a.png"));
            var scaled = image.Scaled(SharedShortFormCases.Twice);
            Multiplot multiplot = new();
            multiplot.AddPlot(new());
            var whole = multiplot.SavePng(Path.Combine(folder.FullName, "b.png"));
            var wide = multiplot.SavePng(Path.Combine(folder.FullName, "c.png"), SharedShortFormCases.Size);
            var bytes = image.GetImageBytes();

            await Assert.That(new FileInfo(jpeg.Path).Length).IsGreaterThan(0);
            await Assert.That(new FileInfo(webp.Path).Length).IsGreaterThan(0);
            await Assert.That(new FileInfo(png.Path).Length).IsGreaterThan(0);
            await Assert.That(scaled.Width).IsEqualTo(SharedShortFormCases.Size * SharedShortFormCases.Twice);
            await Assert.That(new FileInfo(whole.Path).Length).IsGreaterThan(0);
            await Assert.That(new FileInfo(wide.Path).Length).IsGreaterThan(0);
            await Assert.That(ImageOperations.GetImageHtml(bytes)).IsEqualTo(ImageOperations.GetImageHtml(bytes, "png", string.Empty, string.Empty));
            await Assert.That(ImageOperations.GetImageHtml(bytes, "bmp")).IsEqualTo(ImageOperations.GetImageHtml(bytes, "bmp", string.Empty, string.Empty));
            await Assert.That(ImageOperations.GetImageHtml(bytes, "bmp", "big")).IsEqualTo(ImageOperations.GetImageHtml(bytes, "bmp", "big", string.Empty));
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
