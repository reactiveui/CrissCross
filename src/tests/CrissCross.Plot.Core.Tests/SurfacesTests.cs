// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the making of drawing surfaces.</summary>
public sealed class SurfacesTests
{
    /// <summary>A surface of an ordinary size can be drawn on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_MakesASurfaceOfTheSize()
    {
        const int Width = 30;
        const int Height = 20;

        using var surface = Surfaces.Create(new(Width, Height));
        using var image = surface.Snapshot();

        using (Assert.Multiple())
        {
            await Assert.That(image.Width).IsEqualTo(Width);
            await Assert.That(image.Height).IsEqualTo(Height);
        }
    }

    /// <summary>A size Skia cannot hold gives an error that says the size and what to do.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_WithNoPixels_SaysSo() =>
        await Assert.That(static () => Surfaces.Create(new(0, 1)))
            .Throws<InvalidOperationException>()
            .WithMessage("A drawing surface of 0 by 1 pixels could not be made. Use a smaller size.");
}
