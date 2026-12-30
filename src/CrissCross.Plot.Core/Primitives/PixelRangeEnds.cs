// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>The ends of a range of pixels.</summary>
/// <param name="Low">The smaller end.</param>
/// <param name="High">The larger end.</param>
internal readonly record struct PixelRangeEnds(float Low, float High);
