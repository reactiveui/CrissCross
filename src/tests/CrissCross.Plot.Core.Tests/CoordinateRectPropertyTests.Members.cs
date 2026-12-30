// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinateRect</c>.</summary>
public sealed partial class CoordinateRectPropertyTests
{
    /// <summary>Checks equal areas hash alike, and areas that differ at one side are not equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHashCode_AgreesWithEquality()
    {
        var checks = PropertyCheck.Holds(Views, static input =>
        {
            var area = new CoordinateRect(input.Left, input.Right, input.Bottom, input.Top);
            var same = new CoordinateRect(input.Left, input.Right, input.Bottom, input.Top);
            return same == area && same.GetHashCode() == area.GetHashCode() && area != new CoordinateRect(input.Left, input.Right, input.Bottom, input.Top + 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
