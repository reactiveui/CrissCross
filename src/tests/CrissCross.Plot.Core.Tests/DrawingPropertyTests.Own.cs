// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Drawing</c>.</summary>
public sealed partial class DrawingPropertyTests
{
    /// <summary>Checks the file holds a picture of the surface's size and color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavePng_WritesTheSurfaceAsAPicture()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Ten], Gen.Int[1, Ten], static (a, b) => new Pixel(a, b)), static input =>
        {
            using var surface = SKSurface.Create(new SKImageInfo((int)input.X, (int)input.Y));
            surface.Canvas.Clear(SKColors.Red);
            var path = Path.Combine(Path.GetTempPath(), $"{Path.GetRandomFileName()}.png");
            CrissCross.Plot.Drawing.SavePng(surface, path);
            using var read = SKBitmap.Decode(path);
            File.Delete(path);
            return read.Width == (int)input.X && read.Height == (int)input.Y && read.GetPixel(0, 0) == SKColors.Red;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
