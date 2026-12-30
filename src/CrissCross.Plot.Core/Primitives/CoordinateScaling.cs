// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>The factors and offsets a data source applies to its positions and values.</summary>
/// <param name="FactorX">The horizontal factor.</param>
/// <param name="OffsetX">The horizontal offset.</param>
/// <param name="FactorY">The vertical factor.</param>
/// <param name="OffsetY">The vertical offset.</param>
[System.Diagnostics.DebuggerDisplay("CoordinateScaling: {FactorX} {OffsetX} {FactorY} {OffsetY}")]
public readonly record struct CoordinateScaling(double FactorX, double OffsetX, double FactorY, double OffsetY);
