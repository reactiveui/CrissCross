// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>PixelRect</c>.</summary>
public sealed class PixelRectTests
{
    /// <summary>Checks a pixel rectangle has no area when a side is missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelRectangles_WithAMissingSideHaveNoArea()
    {
        await Assert.That(PixelRect.NaN.HasArea).IsFalse();
        await Assert.That(PixelRect.Zero.HasArea).IsFalse();
        await Assert.That(new PixelRect(1, 1).HasArea).IsTrue();
        await Assert.That(new PixelRect([]).HasArea).IsFalse();
    }
}
