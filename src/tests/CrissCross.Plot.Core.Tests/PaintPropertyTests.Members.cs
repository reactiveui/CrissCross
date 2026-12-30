// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Paint</c>.</summary>
public sealed partial class PaintPropertyTests
{
    /// <summary>Checks lines of larger text are further apart, a shader is kept, and disposal frees the paint.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontSpacingSKShaderAndDispose_ActOnTheNativePaint()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Reach], static input =>
        {
            var paint = Paint.NewDisposablePaint();
            paint.TextSize = input;
            var small = paint.FontSpacing;
            paint.TextSize = input * Two;
            var right = paint.FontSpacing > small && small > 0;
            using var shader = SKShader.CreateColor(SKColors.Red);
            paint.SKShader = shader;
            right &= ReferenceEquals(paint.SKShader, shader);
            var native = paint.SKPaint;
            paint.Dispose();
            return right && native.Handle == IntPtr.Zero;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
