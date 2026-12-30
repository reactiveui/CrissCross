// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Vertex</c>.</summary>
public sealed class VertexPropertyTests
{
    /// <summary>The I and J coordinates are what they were made from, and two vertices match only when both do.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task I_And_J_DecideTheVertex()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int, Gen.Int, Gen.Int[0, 1], Drawn.Of), static input =>
        {
            var (i, j, shift) = input;
            Vertex vertex = new(i, j);
            var other = vertex with { J = unchecked(j + shift) };
            return vertex.I == i && vertex.J == j && other.I == i && (vertex == other) == (shift == 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
