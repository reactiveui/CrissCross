// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>A labeled tick of a financial axis, placed at one of its dates.</summary>
/// <param name="Index">The index of the date the tick sits on.</param>
/// <param name="Label">The text of the tick.</param>
[System.Diagnostics.DebuggerDisplay("FinancialTick: {Index} {Label}")]
public readonly record struct FinancialTick(int Index, string Label);
