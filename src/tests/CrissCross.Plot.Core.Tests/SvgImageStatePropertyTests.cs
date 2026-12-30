// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="SvgImageState"/> through the image that holds it.</summary>
public sealed class SvgImageStatePropertyTests
{
    /// <summary>The largest side.</summary>
    private const int Largest = 200;

    /// <summary>Checks reading the document ends the drawing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetXml_FinishesTheCanvas()
    {
        var side = Gen.Int[1, Largest];
        var checks = PropertyCheck.Holds(Gen.Select(side, side, Drawn.Of), static run =>
        {
            using SvgImage image = new(run.First, run.Second);
            var drawing = new SvgImageState(image.Canvas);
            var document = image.GetXml();
            var finished = drawing with { Canvas = null };
            try
            {
                _ = image.Canvas;
                return false;
            }
            catch (InvalidOperationException)
            {
                return finished.Canvas is null && document.Contains("<svg", StringComparison.Ordinal);
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
