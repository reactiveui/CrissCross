// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ArrowheadLine</c>.</summary>
public sealed class ArrowheadLinePropertyTests
{
    /// <summary>Checks the shape paints between its base and tip and no further from them than its head.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_PaintsAroundTheArrow()
    {
        var checks = PropertyCheck.Holds(ShapeChecks.Lines, static input =>
            ShapeChecks.ArrowStaysByItsLine(input, new CrissCross.Plot.ArrowShapes.ArrowheadLine().Render));

        await Assert.That(checks).IsGreaterThan(0);
    }
}
