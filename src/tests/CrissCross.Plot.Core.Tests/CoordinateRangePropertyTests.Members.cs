// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinateRange</c>.</summary>
public sealed partial class CoordinateRangePropertyTests
{
    /// <summary>Checks equal ranges hash alike, and ranges that differ at one end are not equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHashCode_AgreesWithEquality()
    {
        var checks = PropertyCheck.Holds(Views, static input =>
        {
            var range = input.XRange;
            var same = new CoordinateRange(range.Value1, range.Value2);
            return same == range && same.GetHashCode() == range.GetHashCode() && range != new CoordinateRange(range.Value1, range.Value2 + 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
