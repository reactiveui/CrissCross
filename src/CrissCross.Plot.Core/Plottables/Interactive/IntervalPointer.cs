// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables.Interactive;

/// <summary>Where the pointer is relative to an item that covers an interval of one axis.</summary>
/// <param name="OverFirstEdge">Whether the pointer is over the first edge.</param>
/// <param name="OverSecondEdge">Whether the pointer is over the second edge.</param>
/// <param name="Position">The pointer coordinate along the axis.</param>
internal readonly record struct IntervalPointer(bool OverFirstEdge, bool OverSecondEdge, double Position);
