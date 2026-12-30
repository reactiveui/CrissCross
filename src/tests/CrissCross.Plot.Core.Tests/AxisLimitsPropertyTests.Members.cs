// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisLimits</c>.</summary>
public sealed partial class AxisLimitsPropertyTests
{
    /// <summary>Checks equal limits hash alike, and limits that differ at one side are not equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHashCode_AgreesWithEquality()
    {
        var checks = PropertyCheck.Holds(Views, static input =>
        {
            var same = new AxisLimits(input.Left, input.Right, input.Bottom, input.Top);
            return same == input && same.GetHashCode() == input.GetHashCode() && input != new AxisLimits(input.Left, input.Right + 1, input.Bottom, input.Top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
