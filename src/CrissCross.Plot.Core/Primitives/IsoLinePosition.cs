// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>An isoline to draw and its label.</summary>
/// <param name="Intercept">Where the line crosses the horizontal axis.</param>
/// <param name="Label">The label.</param>
[System.Diagnostics.DebuggerDisplay("IsoLinePosition: {Intercept}")]
public readonly record struct IsoLinePosition(double Intercept, string Label);
