// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ImageFormats</c>.</summary>
public sealed class ImageFormatsPropertyTests
{
    /// <summary>Checks the conversions between the library's kinds and the drawing kinds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Conversions_KeepTheirMeaning()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, SharedLibraryContractCases.Most], Gen.Int[1, SharedLibraryContractCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (a, b, flag) = input;
            SKRect rect = new(a, b, a + b, b + a);
            SKRectI whole = new(a, b, a + b, b + a);
            var pixels = rect.ToPixelRect();
            var wholePixels = whole.ToPixelRect();
            var weight = flag ? FontWeight.Bold : FontWeight.Normal;
            var slant = flag ? FontSlant.Italic : FontSlant.Upright;
            var spacing = flag ? FontSpacing.Condensed : FontSpacing.Normal;
            var horizontal = flag ? Edge.Top : Edge.Left;
            var across = flag ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            var html = ImageOperations.GetImageHtml([(byte)a, (byte)b], "png", "kind", "look");
            return SharedLibraryContractCases.Near(pixels.Left, a) && SharedLibraryContractCases.Near(pixels.Top, b) && SharedLibraryContractCases.Near(wholePixels.Right, a + b)
                && SharedLibraryContractCases.Near(wholePixels.Bottom, b + a)
                && weight.ToSKFontStyleWeight() == (flag ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal)
                && slant.ToSKFontStyleSlant() == (flag ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright)
                && spacing.ToSKFontStyleWidth() == (flag ? SKFontStyleWidth.Condensed : SKFontStyleWidth.Normal)
                && horizontal.IsHorizontal() == flag && across.ToSKTextAlign() == (flag ? SKTextAlign.Left : SKTextAlign.Right)
                && html.Contains("kind", StringComparison.Ordinal) && html.Contains("look", StringComparison.Ordinal)
                && ImageFormat.Png.IsRasterFormat() && !ImageFormat.Svg.IsRasterFormat() && ImageFormat.Jpeg.ToSKFormat() == SKEncodedImageFormat.Jpeg
                && ImageFormats.FromFileExtension(".png") == ImageFormat.Png && ImageFormats.FromFilename($"picture{a}.png") == ImageFormat.Png;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
