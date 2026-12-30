// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>EdgeExtensions</c>.</summary>
public sealed class EdgeExtensionsPropertyTests
{
    /// <summary>Checks every edge is one of horizontal and vertical, and an unknown edge is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsHorizontalAndIsVertical_SplitTheEdges()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Three, 8], static input =>
        {
            var edge = (Edge)input;
            return Enum.IsDefined(edge)
                ? edge.IsHorizontal() == edge is Edge.Top or Edge.Bottom && edge.IsVertical() != edge.IsHorizontal()
                : Refuses<ArgumentOutOfRangeException>(() => _ = edge.IsHorizontal()) && Refuses<ArgumentOutOfRangeException>(() => _ = edge.IsVertical());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
