// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>A color as red, green and blue channels.</summary>
/// <param name="Red">Red from 0 to 1.</param>
/// <param name="Green">Green from 0 to 1.</param>
/// <param name="Blue">Blue from 0 to 1.</param>
[System.Diagnostics.DebuggerDisplay("RgbColor: {Red}, {Green}, {Blue}")]
internal readonly record struct RgbColor(double Red, double Green, double Blue);
