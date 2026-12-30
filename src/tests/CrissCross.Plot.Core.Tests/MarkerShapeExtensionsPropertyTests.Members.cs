// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MarkerShapeExtensions</c>.</summary>
public sealed class MarkerShapeExtensionsPropertyTests
{
    /// <summary>Checks each shape makes a marker of its name, line shapes are those that are open or all lines, and an unknown shape is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateMarker_MakesTheNamedShape()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Two, 40], static input =>
        {
            var shape = (MarkerShape)input;
            if (!Enum.IsDefined(shape))
            {
                return Refuses<ArgumentOutOfRangeException>(() => _ = shape.CreateMarker()) && !shape.IsLineOnly();
            }

            var name = shape.ToString();
            var lines = name.StartsWith("Open", StringComparison.Ordinal)
                || shape is MarkerShape.Eks or MarkerShape.Cross or MarkerShape.VerticalBar or MarkerShape.HorizontalBar
                    or MarkerShape.TriUp or MarkerShape.TriDown or MarkerShape.Asterisk or MarkerShape.HashTag;
            return string.Equals(shape.CreateMarker().ToString()!.Split('.')[^1], name, StringComparison.Ordinal) && shape.IsLineOnly() == lines;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
