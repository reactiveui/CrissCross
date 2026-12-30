// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>The nodes of a built segment tree. A rebuild on another thread swaps them as one reference.</summary>
/// <typeparam name="T">The type of value in the tree.</typeparam>
/// <param name="Minimums">The lowest value below each node. The values are updated in place.</param>
/// <param name="Maximums">The highest value below each node. The values are updated in place.</param>
/// <param name="Size">The number of places in each array.</param>
internal sealed record SegmentedTreeNodes<T>(T[] Minimums, T[] Maximums, int Size)
{
    /// <summary>Gets the nodes of a tree that has not been built.</summary>
    internal static SegmentedTreeNodes<T> Empty { get; } = new([], [], 0);
}
