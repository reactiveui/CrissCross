// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AlignmentExtensions</c>.</summary>
public sealed partial class AlignmentExtensionsPropertyTests
{
    /// <summary>Checks each edge test, the fractions and the text alignment agree with the alignment's name, and an unknown value is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Edges_FollowTheNameOfTheAlignment()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Two, 12], static input =>
        {
            var alignment = (Alignment)input;
            if (!Enum.IsDefined(alignment))
            {
                return !alignment.IsUpperEdge() && !alignment.IsLowerEdge() && !alignment.IsLeftEdge() && !alignment.IsRightEdge()
                    && Refuses<ArgumentOutOfRangeException>(() => _ = alignment.ToSKTextAlign()) && Refuses<ArgumentOutOfRangeException>(() => _ = alignment.HorizontalFraction());
            }

            var name = alignment.ToString();
            var align = SKTextAlign.Center;
            if (name.EndsWith("Left", StringComparison.Ordinal))
            {
                align = SKTextAlign.Left;
            }
            else if (name.EndsWith("Right", StringComparison.Ordinal))
            {
                align = SKTextAlign.Right;
            }

            return alignment.IsUpperEdge() == name.StartsWith("Upper", StringComparison.Ordinal) && alignment.IsLowerEdge() == name.StartsWith("Lower", StringComparison.Ordinal)
                && alignment.IsLeftEdge() == name.EndsWith("Left", StringComparison.Ordinal) && alignment.IsRightEdge() == name.EndsWith("Right", StringComparison.Ordinal)
                && alignment.ToSKTextAlign() == align;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
