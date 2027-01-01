// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <see cref="AxisRangeResizer"/>.</summary>
public sealed class AxisRangeResizerTests
{
    /// <summary>The low end of the sample range.</summary>
    private const double Low = 2;

    /// <summary>The high end of the sample range.</summary>
    private const double High = 10;

    /// <summary>The length the range is given.</summary>
    private const double Length = 4;

    /// <summary>The low end the range has once it is four long about its middle.</summary>
    private const double ResizedLow = 4;

    /// <summary>The high end the range has once it is four long about its middle.</summary>
    private const double ResizedHigh = 8;

    /// <summary>Checks a range is given a length about its middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithLength_ResizesAboutTheMiddle()
    {
        var resized = AxisRangeResizer.WithLength(new(Low, High), Length);

        await Assert.That(resized).IsEqualTo(new(ResizedLow, ResizedHigh));
    }

    /// <summary>Checks a range that runs from high to low still runs that way after it is resized.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithLength_KeepsTheDirectionOfAnInvertedRange()
    {
        var resized = AxisRangeResizer.WithLength(new(High, Low), Length);

        await Assert.That(resized).IsEqualTo(new(ResizedHigh, ResizedLow));
        await Assert.That(resized.IsInverted).IsTrue();
    }

    /// <summary>Checks a length of zero leaves both ends at the middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithLength_OfZero_LeavesBothEndsAtTheMiddle()
    {
        var range = new CoordinateRange(Low, High);

        var resized = AxisRangeResizer.WithLength(range, 0);

        await Assert.That(resized).IsEqualTo(new(range.Center, range.Center));
    }
}
