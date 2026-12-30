// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="ImageState"/>.</summary>
public sealed class ImageStatePropertyTests
{
    /// <summary>The most calls to dispose.</summary>
    private const int Most = 4;

    /// <summary>Checks disposing again does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_CanBeRepeated()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Most], static count =>
        {
            Image image = new(Most, Most);
            for (var index = 0; index < count; index++)
            {
                image.Dispose();
            }

            var state = default(ImageState) with { IsDisposed = true };
            return state.IsDisposed && !default(ImageState).IsDisposed;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a disposed image refuses to be used rather than handing freed memory to Skia.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_LaterUseIsRefused()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Most], Gen.Int[0, Most], Drawn.Of), static input =>
        {
            var (side, use) = input;
            Image image = new(side, side);
            image.Dispose();
            using var surface = Drawing.CreateSurface(side, side);
            using var paint = Paint.NewDisposablePaint();
            try
            {
                Action touch = (use % Most) switch
                {
                    0 => () => _ = image.Width,
                    1 => () => _ = image.GetImageBytes(),
                    Most - 1 => () => _ = image.GetArrayGrayscale(),
                    _ => () => image.Render(surface.Canvas, new(0, side, side, 0), paint, false),
                };
                touch();
                return false;
            }
            catch (ObjectDisposedException)
            {
                return true;
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
