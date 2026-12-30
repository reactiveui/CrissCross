// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>The edges of the stacked ranges of one category.</summary>
/// <param name="Name">The category name.</param>
/// <param name="EdgeValues">The edges, from the bottom of the stack.</param>
[System.Diagnostics.DebuggerDisplay("NamedEdgeValues: {Name}")]
public readonly record struct NamedEdgeValues(string Name, double[] EdgeValues);
