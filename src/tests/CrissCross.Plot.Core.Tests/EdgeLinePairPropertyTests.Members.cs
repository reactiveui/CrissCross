// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>EdgeLinePair</c>.</summary>
public sealed partial class EdgeLinePairPropertyTests
{
    /// <summary>Checks a pair keeps the ends of its second line apart from those of its first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task First1AndSecond1_AreTheSecondLinesEnds()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new Coordinates(a, b)), static input =>
        {
            IEdge[] edges = [new VerticalEdge(new((int)input.X, 0)), new VerticalEdge(new((int)input.Y, 1)), new VerticalEdge(new((int)input.X, Two)), new VerticalEdge(new((int)input.Y, Three))];
            var pair = new EdgeLinePair(edges[0], edges[1], edges[Two], edges[Three], 1);
            return ReferenceEquals(pair.First1, edges[Two]) && ReferenceEquals(pair.Second1, edges[Three]);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
