// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>The column and row of a cell of a grid.</summary>
/// <param name="X">The column.</param>
/// <param name="Y">The row.</param>
[System.Diagnostics.DebuggerDisplay("CellIndex: {X}")]
public readonly record struct CellIndex(int X, int Y);
