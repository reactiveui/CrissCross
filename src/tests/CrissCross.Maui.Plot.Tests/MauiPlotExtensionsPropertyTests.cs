// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
using SkiaSharp.Views.Maui;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="MauiPlotExtensions"/>.</summary>
public sealed class MauiPlotExtensionsPropertyTests
{
    /// <summary>The largest pointer position tried.</summary>
    private const int Largest = 100;

    /// <summary>Verifies the action carries the position it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToAction_KeepsThePosition()
    {
        var buttons = Gen.OneOf(SKMouseButton.Left, SKMouseButton.Middle, SKMouseButton.Right);
        var position = Gen.Int[-Largest, Largest];

        Gen.Select(buttons, Gen.Bool, position, position, Drawn.Of).Sample(static (button, pressed, x, y) =>
        {
            var pixel = new Pixel(x, y);

            return button.ToAction(pressed, pixel) is CrissCross.Plot.Interactivity.IMouseButtonAction action && action.IsPressed == pressed && action.Pixel.Equals(pixel);
        });
        await Assert.That(buttons).IsNotNull();
    }
}
