// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Coordinates3d</c>.</summary>
public sealed partial class Coordinates3dPropertyTests
{
    /// <summary>Checks a point keeps its height, and points differ when only their heights do.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Z_IsTheHeightThatDecidesEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Gen.Int[1, Reach], static (a, b) => new Coordinates(a, b)), static input =>
        {
            var point = new Coordinates3d(1, Two, input.X);
            var raised = point with { Z = input.X + input.Y };
            return Exactly.Same(point.Z, input.X) && Exactly.Same(raised.Z, input.X + input.Y) && !point.Equals(raised) && point.Equals(new(1, Two, input.X));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
