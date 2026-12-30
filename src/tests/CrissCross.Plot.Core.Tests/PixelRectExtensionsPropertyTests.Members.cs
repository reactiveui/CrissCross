// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelRectExtensions</c>.</summary>
public sealed class PixelRectExtensionsPropertyTests
{
    /// <summary>Checks a drawing rectangle keeps its sides, whether its numbers are whole or not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPixelRect_KeepsEverySide()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, Gen.Int[0, 40], Gen.Int[0, 40], static (a, b, c, d) => new SKRectI(a, b, a + c, b + d)), static input =>
        {
            var whole = input.ToPixelRect();
            var real = new SKRect(input.Left + (float)OneHalf, input.Top + (float)OneHalf, input.Right + (float)OneHalf, input.Bottom + (float)OneHalf).ToPixelRect();
            return Exactly.Same(whole.Left, input.Left) && Exactly.Same(whole.Right, input.Right) && Exactly.Same(whole.Top, input.Top)
                && Exactly.Same(whole.Bottom, input.Bottom) && Exactly.Same(real.Left, input.Left + (float)OneHalf) && Exactly.Same(real.Bottom, input.Bottom + (float)OneHalf);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
