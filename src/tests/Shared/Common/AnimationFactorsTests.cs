// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="AnimationFactors"/>.</summary>
public sealed class AnimationFactorsTests
{
    /// <summary>The whole distance.</summary>
    private const double Distance = 80;

    /// <summary>The share that is done.</summary>
    private const double Share = 0.5;

    /// <summary>Checks the share of the distance is given, turned around on request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scale_GivesTheShareOfTheDistance()
    {
        await Assert.That(AnimationFactors.Scale([Distance, Share], null)).IsEqualTo(Distance * Share);
        await Assert.That(AnimationFactors.Scale([Distance, Share], "negative")).IsEqualTo(-(Distance * Share));
    }

    /// <summary>Checks a value that is not a double gives no distance.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scale_WithoutNumbers_GivesZero()
    {
        await Assert.That(AnimationFactors.Scale([null, Share], null)).IsEqualTo(0D);
        await Assert.That(AnimationFactors.Scale([Distance, "half"], null)).IsEqualTo(0D);
    }
}
