// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the number of values a range tree can be built for.</summary>
public sealed class SegmentedTreeCapacityTests
{
    /// <summary>The largest capacity is the largest power of two that an int holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Maximum_IsTheLargestPowerOfTwo()
    {
        const int Exponent = 30;

        using (Assert.Multiple())
        {
            await Assert.That(int.IsPow2(SegmentedTreeCapacity.Maximum)).IsTrue();
            await Assert.That(int.Log2(SegmentedTreeCapacity.Maximum)).IsEqualTo(Exponent);
        }
    }

    /// <summary>One value and the most values are accepted.</summary>
    /// <param name="length">The number of values.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1)]
    [Arguments(SegmentedTreeCapacity.Maximum)]
    public async Task Validate_AcceptsWhatFits(int length) =>
        await Assert.That(() => SegmentedTreeCapacity.Validate(length)).ThrowsNothing();

    /// <summary>No values are refused, naming the property that holds them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Validate_RefusesNoValues() =>
        await Assert.That(static () => SegmentedTreeCapacity.Validate(0)).Throws<ArgumentOutOfRangeException>().WithParameterName("SourceArray");

    /// <summary>One value too many is refused, saying the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Validate_RefusesOneTooMany()
    {
        var error = await Assert.That(static () => SegmentedTreeCapacity.Validate(SegmentedTreeCapacity.Maximum + 1))
            .Throws<ArgumentOutOfRangeException>();

        using (Assert.Multiple())
        {
            await Assert.That(error!.ParamName).IsEqualTo("SourceArray");
            await Assert.That(error.Message).Contains("The source array cannot exceed 1073741824 elements.");
        }
    }

    /// <summary>The largest int is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Validate_RefusesTheLargestInt() =>
        await Assert.That(static () => SegmentedTreeCapacity.Validate(int.MaxValue)).Throws<ArgumentOutOfRangeException>();
}
