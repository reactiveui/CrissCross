// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ContourLine</c>.</summary>
public sealed partial class ContourLinePropertyTests
{
    /// <summary>Checks every line found lies at one of the levels asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Z_IsTheLevelOfTheLine()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Four], static input =>
        {
            Coordinates3d[] points = [new(0, 0, 0), new(Ten, 0, Ten), new(0, Ten, Ten), new(Ten, Ten, Ten + Ten)];
            double[] levels = [input, input + Five];
            var lines = new TriangulatedIrregularNetwork(points).GetContourLines(levels);
            var right = lines.Length > 0;
            foreach (var line in lines)
            {
                right &= Exactly.Same(line.Z, levels[0]) || Exactly.Same(line.Z, levels[1]);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
