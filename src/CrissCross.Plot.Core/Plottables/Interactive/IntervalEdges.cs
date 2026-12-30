// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables.Interactive;

/// <summary>The two edges of an item along one axis.</summary>
/// <param name="First">The coordinate of the first edge.</param>
/// <param name="Second">The coordinate of the second edge.</param>
internal readonly record struct IntervalEdges(double First, double Second);
