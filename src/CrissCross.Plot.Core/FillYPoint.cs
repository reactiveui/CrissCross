// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>One position of a filled area, with the upper and lower values there.</summary>
/// <param name="X">The position along the horizontal axis.</param>
/// <param name="Top">The upper value of the area.</param>
/// <param name="Bottom">The lower value of the area.</param>
[System.Diagnostics.DebuggerDisplay("FillYPoint: {X} {Top} {Bottom}")]
public readonly record struct FillYPoint(double X, double Top, double Bottom);
