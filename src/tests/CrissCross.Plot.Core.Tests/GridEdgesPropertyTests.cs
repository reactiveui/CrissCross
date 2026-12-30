// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the comparing of grid edges by their start.</summary>
public sealed class GridEdgesPropertyTests
{
    /// <summary>The highest row or column of a vertex.</summary>
    private const int LastCell = 3;

    /// <summary>The rows and columns of two vertices.</summary>
    private static readonly Gen<Drawn<int, int, int, int>> _vertices =
        Gen.Select(Gen.Int[0, LastCell], Gen.Int[0, LastCell], Gen.Int[0, LastCell], Gen.Int[0, LastCell], Drawn.Of);

    /// <summary>Edges that start at one vertex match and hash alike, and others do not match.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GridEdges_CompareByTheStartVertex() =>
        await Assert.That(PropertyCheck.Holds(_vertices, static input =>
        {
            var (row, column, otherRow, otherColumn) = input;
            Vertex one = new(row, column);
            Vertex two = new(otherRow, otherColumn);
            var same = row == otherRow && column == otherColumn;
            return GridEdges.StartAtSameVertex(one, two) == same
                && (!same || GridEdges.GetStartHashCode(one) == GridEdges.GetStartHashCode(two));
        })).IsGreaterThan(0);
}
