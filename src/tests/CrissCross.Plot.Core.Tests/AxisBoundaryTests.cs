// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using static CrissCross.Plot.Core.Tests.RangedAxis;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks moving an axis to stay within, or to cover, a boundary.</summary>
public sealed class AxisBoundaryTests
{
    /// <summary>A view already inside is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Adjust_Inside_ChangesNothing()
    {
        const double Start = 2;
        const double End = 4;
        const double Limit = 10;
        var axis = CreateAxis(Start, End);

        AxisBoundary.Adjust(axis, new(0, Limit), true);

        using (Assert.Multiple())
        {
            await Assert.That(axis.Min).IsEqualTo(Start);
            await Assert.That(axis.Max).IsEqualTo(End);
        }
    }
}
