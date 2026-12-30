// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>RandomDataGenerator</c>.</summary>
public sealed class RandomDataGeneratorTests
{
    /// <summary>Checks the random generator fills in a spread of one and no offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomData_ShortFormsFillInTheSpread()
    {
        RandomDataGenerator data = new(0);
        RandomDataGenerator same = new(0);

        await Assert.That(data.RandomNormalNumber(SharedShortFormCases.Value)).IsEqualTo(same.RandomNormalNumber(SharedShortFormCases.Value, 1));
        await Assert.That(data.RandomSample(SharedShortFormCases.Count, SharedShortFormCases.Value).AsSpan().SequenceEqual(same.RandomSample(
            SharedShortFormCases.Count,
            SharedShortFormCases.Value,
            0))).IsTrue();
        await Assert.That(data.RandomNormalSample(SharedShortFormCases.Count).AsSpan().SequenceEqual(same.RandomNormalSample(SharedShortFormCases.Count, 0, 1))).IsTrue();
        await Assert.That(data.RandomNormalSample(SharedShortFormCases.Count, SharedShortFormCases.Value).AsSpan().SequenceEqual(same.RandomNormalSample(
            SharedShortFormCases.Count,
            SharedShortFormCases.Value,
            1))).IsTrue();
        await Assert.That(data.RandomWalk(SharedShortFormCases.Count).AsSpan().SequenceEqual(same.RandomWalk(SharedShortFormCases.Count, 1, 0, 0))).IsTrue();
        await Assert.That(data.RandomWalk(SharedShortFormCases.Count, SharedShortFormCases.Value).AsSpan().SequenceEqual(same.RandomWalk(
            SharedShortFormCases.Count,
            SharedShortFormCases.Value,
            0,
            0))).IsTrue();
    }
}
