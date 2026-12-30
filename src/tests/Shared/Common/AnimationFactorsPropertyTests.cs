// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="AnimationFactors"/>.</summary>
public sealed class AnimationFactorsPropertyTests
{
    /// <summary>The longest generated distance.</summary>
    private const int Longest = 10_000;

    /// <summary>Checks turning the result around only changes its sign.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scale_Negative_MirrorsTheResult() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Longest], Gen.Double.Unit, Drawn.Of).Sample(
            static (distance, share) =>
            {
                object?[] values = [(double)distance, share];
                return Math.Abs(AnimationFactors.Scale(values, "negative") + AnimationFactors.Scale(values, null)) < double.Epsilon;
            })).ThrowsNothing();
}
