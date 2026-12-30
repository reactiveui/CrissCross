// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>A numeral and the amount it stands for.</summary>
/// <param name="Value">The amount.</param>
/// <param name="Text">The letters.</param>
[System.Diagnostics.DebuggerDisplay("RomanNumeral: {Text}")]
internal readonly record struct RomanNumeral(int Value, string Text);
