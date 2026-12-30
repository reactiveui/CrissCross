// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Evenly spaced samples that never change, with a tree of their ranges.</summary>
/// <typeparam name="T">The sample type.</typeparam>
/// <param name="ys">The samples.</param>
/// <param name="period">The distance between samples.</param>
[System.Diagnostics.DebuggerDisplay("SignalConstSource: {Length}")]
public partial class SignalConstSource<T>(T[] ys, double period) : ISampledSignalSource
    where T : struct, IComparable
{
    /// <summary>The samples.</summary>
    private readonly T[] _ys = ys;

    /// <summary>Gets the tree of block ranges.</summary>
    public SegmentedTree<T> SegmentedTree { get; } = new(ys);
}
