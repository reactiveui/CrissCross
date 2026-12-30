// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables.Interactive;

/// <summary>Where a line segment with handles is, in the direction it runs and across it.</summary>
/// <param name="First">The coordinate of the first end, along the segment.</param>
/// <param name="Second">The coordinate of the second end, along the segment.</param>
/// <param name="Cross">The coordinate of the whole segment, across it.</param>
internal readonly record struct SegmentPlacement(double First, double Second, double Cross);
