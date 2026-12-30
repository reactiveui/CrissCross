// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Image</c>.</summary>
public sealed partial class ImagePropertyTests
{
    /// <summary>Checks each gray is the average of its pixel's channels, and disposal frees the picture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetArrayGrayscaleAndDispose_ReadThenFree()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Six], Gen.Int[1, Six], Gen.Byte, Gen.Byte, Gen.Byte, static (w, h, r, g, b) => new FillCase(w, h, new(r, g, b))), static input =>
        {
            var image = new Image(input.Width, input.Height, input.Color);
            var gray = image.GetArrayGrayscale();
            var expected = (byte)((input.Color.Red + input.Color.Green + input.Color.Blue) / Three);
            var right = gray.GetLength(0) == input.Height && gray.GetLength(1) == input.Width;
            for (var y = 0; right && y < input.Height; y++)
            {
                for (var x = 0; right && x < input.Width; x++)
                {
                    right = gray[y, x] == expected;
                }
            }

            image.Dispose();
            image.Dispose();
            return right && Refuses<ObjectDisposedException>(() => _ = image.SKImage);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A picture of one color.</summary>
    /// <param name="Width">The width.</param>
    /// <param name="Height">The height.</param>
    /// <param name="Color">The color.</param>
    private readonly record struct FillCase(int Width, int Height, Color Color);
}
