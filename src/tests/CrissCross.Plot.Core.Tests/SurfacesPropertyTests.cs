// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the making of surfaces for any size.</summary>
public sealed class SurfacesPropertyTests
{
    /// <summary>A size with pixels gives a surface of that size, and a size without any gives the explained error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_GivesTheSizeOrExplains()
    {
        var sides = Gen.Int[-3, 40];

        await Assert.That(PropertyCheck.Holds(Gen.Select(sides, sides, Drawn.Of), static input =>
        {
            var (width, height) = input;
            try
            {
                using var surface = Surfaces.Create(new(width, height));
                using var image = surface.Snapshot();
                return width > 0 && height > 0 && image.Width == width && image.Height == height;
            }
            catch (InvalidOperationException error)
            {
                return (width <= 0 || height <= 0)
                    && error.Message == string.Create(CultureInfo.InvariantCulture, $"A drawing surface of {width} by {height} pixels could not be made. Use a smaller size.");
            }
        })).IsGreaterThan(0);
    }
}
