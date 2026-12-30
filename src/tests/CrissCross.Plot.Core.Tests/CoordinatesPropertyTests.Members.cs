// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Coordinates</c>.</summary>
public sealed partial class CoordinatesPropertyTests
{
    /// <summary>Checks a place taken apart gives its two positions, and put together again is the same place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Deconstruct_GivesXThenY()
    {
        var checks = PropertyCheck.Holds(Gen.Select(AnyNumber, AnyNumber, static (x, y) => new Coordinates(x, y)), static input =>
        {
            var (x, y) = input;
            return Exactly.Same(x, input.X) && Exactly.Same(y, input.Y) && new Coordinates(x, y).Equals(input);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
