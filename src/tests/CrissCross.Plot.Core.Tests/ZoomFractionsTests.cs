// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the check of zoom fractions.</summary>
public sealed class ZoomFractionsTests
{
    /// <summary>Checks a fraction of zero is refused on either axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThrowIfNotPositive_RefusesZero()
    {
        await Assert.That(static () => ZoomFractions.ThrowIfNotPositive(0, 1)).Throws<ArgumentException>().WithMessage(ZoomFractions.Message);
        await Assert.That(static () => ZoomFractions.ThrowIfNotPositive(1, 0)).Throws<ArgumentException>().WithMessage(ZoomFractions.Message);
        await Assert.That(static () => ZoomFractions.ThrowIfNotPositive(1, 1)).ThrowsNothing();
    }
}
