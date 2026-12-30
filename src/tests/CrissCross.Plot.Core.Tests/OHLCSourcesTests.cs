// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the ranges of a set of price bars.</summary>
public sealed class OHLCSourcesTests
{
    /// <summary>Verifies an empty set has no limits, and no range on either axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptySet_HasNoRange()
    {
        using (Assert.Multiple())
        {
            await Assert.That(OHLCSources.GetLimits([])).IsEqualTo(AxisLimits.NoLimits);
            await Assert.That(static () => OHLCSources.GetLimitsX([])).Throws<InvalidOperationException>();
            await Assert.That(static () => OHLCSources.GetLimitsY([])).Throws<InvalidOperationException>();
        }
    }

    /// <summary>Verifies indexes the wrong way round have no prices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPriceRange_BackwardsIndexes_IsNotSet() =>
        await Assert.That(OHLCSources.GetPriceRange([], 1, 0)).IsEqualTo(CoordinateRange.NotSet);
}
