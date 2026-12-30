// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelPath</c>.</summary>
public sealed class PixelPathPropertyTests
{
    /// <summary>Checks a path keeps its pixels in order, open or closed, and equals only a path over the same pixels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenAndClosed_KeepThePixels()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-50, 50].Array[0, 8], Gen.Bool, Drawn.Of), static input =>
        {
            var (values, close) = input;
            var pixels = Array.ConvertAll(values, static value => new Pixel(value, value + 1));
            var path = close ? PixelPath.Closed(pixels) : PixelPath.Open(pixels);
            PixelPath same = new(pixels, close);
            IEnumerable<Pixel> listed = new List<Pixel>(pixels);
            var copied = close ? PixelPath.Closed(listed) : PixelPath.Open(listed);
            return path.Close == close && path.Pixels.SequenceEqual(pixels) && copied.Pixels.SequenceEqual(pixels)
                && path == same && (path != same).Equals(false) && path.Equals((object)same) && path.GetHashCode() == same.GetHashCode()
                && path != copied && !path.Equals((object)pixels);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
