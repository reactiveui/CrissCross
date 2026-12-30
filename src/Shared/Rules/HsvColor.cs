// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>A color in the HSV model.</summary>
/// <param name="Hue">Hue in degrees.</param>
/// <param name="Saturation">Saturation from 0 to 1.</param>
/// <param name="Value">Value from 0 to 1.</param>
[System.Diagnostics.DebuggerDisplay("HsvColor: {Hue}, {Saturation}, {Value}")]
internal readonly record struct HsvColor(double Hue, double Saturation, double Value);
