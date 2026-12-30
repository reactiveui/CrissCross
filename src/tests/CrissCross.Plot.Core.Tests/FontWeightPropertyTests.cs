// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SharedTailContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FontWeight</c>.</summary>
public sealed class FontWeightPropertyTests
{
    /// <summary>Checks only the named font weights are turned into Skia weights.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontWeights_AreOnlyTheNamedOnes()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-WeightStep, HeaviestWeight + WeightStep], static number =>
        {
            var weight = (FontWeight)number;
            try
            {
                return (int)weight.ToSKFontStyleWeight() == number && Enum.IsDefined(weight);
            }
            catch (ArgumentOutOfRangeException)
            {
                return !Enum.IsDefined(weight);
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
