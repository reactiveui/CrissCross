// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>A point on screen and the order it came in.</summary>
/// <param name="Point">The point.</param>
/// <param name="Order">The order it came in.</param>
internal readonly record struct OrderedPixel(Pixel Point, int Order);
