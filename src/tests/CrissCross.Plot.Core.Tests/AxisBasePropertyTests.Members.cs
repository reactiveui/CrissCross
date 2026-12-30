// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisBase</c>.</summary>
public sealed partial class AxisBasePropertyTests
{
    /// <summary>Checks the range and the two ends of an axis are one thing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_IsTheTwoEnds()
    {
        var checks = PropertyCheck.Holds(Views, static input =>
        {
            var axis = new ForwardedCases.PlainPanelAxis { Range = new(input.Left, input.Right) };
            var right = Exactly.Same(axis.Min, input.Left) && Exactly.Same(axis.Max, input.Right);
            axis.Min = input.Bottom;
            axis.Max = input.Top;
            return right && Exactly.Same(axis.Range.Value1, input.Bottom) && Exactly.Same(axis.Range.Value2, input.Top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
