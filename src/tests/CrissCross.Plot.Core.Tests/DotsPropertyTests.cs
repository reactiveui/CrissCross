// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Dots</c>.</summary>
public sealed class DotsPropertyTests
{
    /// <summary>Checks each hatch fills with both of its colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hatches_UseBothColors()
    {
        IHatch[] hatches = [new Hatches.Checker(), new Hatches.Dots(), new Hatches.Grid(), new Hatches.Square(), new Hatches.Striped()];
        var seen = new List<Drawn<bool, bool>>();
        foreach (var hatch in hatches)
        {
            var picture = ShapeCatalogueCases.Draw((canvas, paint) =>
            {
                using var shader = hatch.GetShader(Colors.Red, Colors.Blue, new(0, ShapeCatalogueCases.Size, ShapeCatalogueCases.Size, 0));
                paint.SKPaint.Shader = shader;
                canvas.DrawRect(0, 0, ShapeCatalogueCases.Size, ShapeCatalogueCases.Size, paint.SKPaint);
                paint.SKPaint.Shader = null;
            });
            seen.Add(Drawn.Of(ShapeCatalogueCases.Holds(picture, Colors.Red), ShapeCatalogueCases.Holds(picture, Colors.Blue)));
        }

        await Assert.That(seen.TrueForAll(static found => found.First && found.Second)).IsTrue();
    }
}
