// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RootedCoordinateVector</c>.</summary>
public sealed partial class RootedCoordinateVectorPropertyTests
{
    /// <summary>Checks equal arrows hash alike, and arrows rooted elsewhere are not equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHashCode_AgreesWithEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new Coordinates(a, b)), static input =>
        {
            var vector = new RootedCoordinateVector(input, new((float)input.Y, (float)input.X));
            var same = new RootedCoordinateVector(input, new((float)input.Y, (float)input.X));
            return vector.Equals(same) && vector.GetHashCode() == same.GetHashCode()
                && !vector.Equals(new(new(input.X + 1, input.Y), new((float)input.Y, (float)input.X)));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
