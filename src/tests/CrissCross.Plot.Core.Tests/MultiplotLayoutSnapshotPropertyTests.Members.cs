// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MultiplotLayoutSnapshot</c>.</summary>
public sealed class MultiplotLayoutSnapshotPropertyTests
{
    /// <summary>Checks a plot is found where it was last drawn until it is forgotten.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RememberFindForgetAndReset_FollowTheRectangles()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, 50], Gen.Int[1, 50], static (a, b) => new SizeCase(a, b)), static input =>
        {
            using var left = new Plot();
            using var other = new Plot();
            var snapshot = new MultiplotLayoutSnapshot();
            var first = new PixelRect(0, input.Width, input.Height, 0);
            var second = new PixelRect(input.Width + 1, input.Width + input.Width + 1, input.Height, 0);
            var right = snapshot.GetLastRenderRectangle(left) is null && snapshot.GetPlotAtPixel(first.Center) is null;
            snapshot.Remember(left, first);
            snapshot.Remember(other, second);
            right &= snapshot.GetLastRenderRectangle(left).Equals((PixelRect?)first) && ReferenceEquals(snapshot.GetPlotAtPixel(first.Center), left)
                && ReferenceEquals(snapshot.GetPlotAtPixel(second.Center), other) && snapshot.GetPlotAtPixel(new(-1, -1)) is null;
            snapshot.Forget(left);
            right &= snapshot.GetLastRenderRectangle(left) is null && snapshot.GetPlotAtPixel(first.Center) is null && snapshot.GetLastRenderRectangle(other) is not null;
            snapshot.Reset();
            return right && snapshot.GetLastRenderRectangle(other) is null && snapshot.GetPlotAtPixel(second.Center) is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>The size of a part.</summary>
    /// <param name="Width">The width.</param>
    /// <param name="Height">The height.</param>
    private readonly record struct SizeCase(int Width, int Height);
}
