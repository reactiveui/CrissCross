// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>DisposeOfUnmanagedPartKeepsFollowingThePointer</c> and the tests like it compare: empty, number points plotted and item name.</summary>
/// <param name="Empty">The empty.</param>
/// <param name="NumberPointsPlotted">The number points plotted.</param>
/// <param name="ItemName">The item name.</param>
[System.Diagnostics.DebuggerDisplay("EmptyNumberPointsPlottedAndItemName: {ToString(),nq}")]
internal readonly record struct EmptyNumberPointsPlottedAndItemName(int Empty, int NumberPointsPlotted, string? ItemName);
