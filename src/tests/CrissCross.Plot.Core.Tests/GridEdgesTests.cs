// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the comparing of grid edges by the vertex they start at.</summary>
public sealed class GridEdgesTests
{
    /// <summary>A vertex to compare with.</summary>
    private static readonly Vertex _vertex = new(1, 2);

    /// <summary>Edges start at the same vertex only when row and column both match.</summary>
    /// <param name="row">The row of the other vertex.</param>
    /// <param name="column">The column of the other vertex.</param>
    /// <param name="expected">Whether they match.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1, 2, true)]
    [Arguments(0, 2, false)]
    [Arguments(1, 0, false)]
    [Arguments(2, 1, false)]
    public async Task StartAtSameVertex_NeedsRowAndColumn(int row, int column, bool expected) =>
        await Assert.That(GridEdges.StartAtSameVertex(_vertex, new(row, column))).IsEqualTo(expected);

    /// <summary>The hash is the same for the same vertex and differs when row and column are swapped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStartHashCode_FollowsTheVertex()
    {
        var hash = GridEdges.GetStartHashCode(_vertex);
        var same = new Vertex(_vertex.I, _vertex.J);
        var swapped = new Vertex(_vertex.J, _vertex.I);

        using (Assert.Multiple())
        {
            await Assert.That(GridEdges.GetStartHashCode(same)).IsEqualTo(hash);
            await Assert.That(GridEdges.GetStartHashCode(swapped)).IsNotEqualTo(hash);
        }
    }
}
