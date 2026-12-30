// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DataPoint</c>.</summary>
public sealed partial class DataPointPropertyTests
{
    /// <summary>Checks points are equal exactly when their place and number are, hash alike then, and are real when both positions are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EqualsGetHashCodeAndIsReal_FollowTheParts()
    {
        var checks = PropertyCheck.Holds(Gen.Select(AnyNumber, AnyNumber, Count, static (x, y, index) => new DataPoint(x, y, index)), static input =>
        {
            var same = new DataPoint(input.Coordinates, input.Index);
            return input.Equals(same) && input.GetHashCode() == same.GetHashCode() && !input.Equals(new(input.Coordinates, input.Index + 1))
                && input.IsReal == (double.IsFinite(input.X) && double.IsFinite(input.Y));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
