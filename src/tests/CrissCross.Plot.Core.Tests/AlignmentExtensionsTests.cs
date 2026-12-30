// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how far along a direction an alignment sits.</summary>
public sealed class AlignmentExtensionsTests
{
    /// <summary>The fraction of an alignment in the middle.</summary>
    private const float Middle = 0.5F;

    /// <summary>A value that is not one of the nine alignments.</summary>
    private const int Unknown = 99;

    /// <summary>Checks the start edge is zero, the end edge is one, and neither is the middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EdgeFraction_FollowsTheEdges()
    {
        await Assert.That(Alignment.MiddleCenter.EdgeFraction(true, false)).IsEqualTo(0F);
        await Assert.That(Alignment.MiddleCenter.EdgeFraction(false, true)).IsEqualTo(1F);
        await Assert.That(Alignment.MiddleCenter.EdgeFraction(false, false)).IsEqualTo(Middle);
    }

    /// <summary>Checks a value that is not an alignment is refused rather than placed in the middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fractions_OfAnUnknownAlignment_Throw()
    {
        const Alignment Value = (Alignment)Unknown;

        await Assert.That(static () => Value.HorizontalFraction()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Value.VerticalFraction()).Throws<ArgumentOutOfRangeException>();
    }
}
