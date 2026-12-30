// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CanvasState</c>.</summary>
public sealed partial class CanvasStatePropertyTests
{
    /// <summary>Checks drawing stays in the clipped area until clipping is turned off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClipAndDisableClipping_LimitAndFreeDrawing()
    {
        var checks = PropertyCheck.Holds(Gen.Int[Ten, Reach / Two], static input =>
        {
            var clip = new PixelRect(0, input, input, 0);
            var clipped = AxisDrawingChecks.Painted(pack =>
            {
                pack.CanvasState.Save();
                pack.CanvasState.Clip(clip);
                using SKPaint paint = new() { Color = SKColors.Black };
                pack.Canvas.DrawRect(0, 0, Reach, Reach, paint);
                pack.CanvasState.Restore();
            });
            var freed = AxisDrawingChecks.Painted(pack =>
            {
                pack.CanvasState.Save();
                pack.CanvasState.Clip(clip);
                pack.CanvasState.DisableClipping();
                using SKPaint paint = new() { Color = SKColors.Black };
                pack.Canvas.DrawRect(0, 0, Reach, Reach, paint);
            });
            return clipped.Count == input * input && freed.Count == Reach * Reach;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
