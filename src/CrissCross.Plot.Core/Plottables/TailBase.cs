// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;

namespace CrissCross.Plot.Plottables;

/// <summary>The two points where the tail of a tooltip meets its body.</summary>
/// <param name="First">One point.</param>
/// <param name="Second">The other point.</param>
internal readonly record struct TailBase(SKPoint First, SKPoint Second);
