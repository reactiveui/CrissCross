// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Triangulation;

/// <summary>Compares grid edges of one direction, which are told apart by the vertex they start at.</summary>
internal static class GridEdges
{
    /// <summary>The starting value of the hash.</summary>
    private const int HashSeed = 17;

    /// <summary>The factor that mixes each part into the hash.</summary>
    private const int HashFactor = 23;

    /// <summary>Checks whether two edges start at the same vertex.</summary>
    /// <param name="first">The start of one edge.</param>
    /// <param name="second">The start of the other edge.</param>
    /// <returns>Whether the rows and columns match.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool StartAtSameVertex(Vertex first, Vertex second) => first.I == second.I && first.J == second.J;

    /// <summary>Gets the hash of an edge from the vertex it starts at.</summary>
    /// <param name="first">The start of the edge.</param>
    /// <returns>The hash.</returns>
    internal static int GetStartHashCode(Vertex first)
    {
        unchecked
        {
            var hash = HashSeed;
            hash = (hash * HashFactor) + first.I.GetHashCode();
            hash = (hash * HashFactor) + first.J.GetHashCode();
            return hash;
        }
    }
}
