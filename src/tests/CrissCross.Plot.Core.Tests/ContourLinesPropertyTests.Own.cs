// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ContourLines</c>.</summary>
public sealed partial class ContourLinesPropertyTests
{
    /// <summary>Checks more levels than the limit allows are refused, and as many are made.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResourceLimits_RefuseTooManyLevels()
    {
        var checks = PropertyCheck.Holds(Gen.Int[Two, Ten], static input =>
        {
            Coordinates3d[] points = [new(0, 0, 0), new(Ten, 0, Ten), new(0, Ten, Ten), new(Ten, Ten, Ten + Ten)];
            var contour = new ContourLines { ContourLineCount = input, ResourceLimits = new() { MaximumContourLevels = input + Two } };
            contour.Update(points);
            var made = contour.Lines.Count > 0;
            contour.ContourLineCount = input + Ten;
            return made && Refuses<ArgumentOutOfRangeException>(() => contour.Update(points));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
