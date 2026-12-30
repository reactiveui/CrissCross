// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>AxisKinds</c> and the tests like it compare: kinds and is date.</summary>
/// <param name="Kinds">The kinds.</param>
/// <param name="IsDate">The is date.</param>
[System.Diagnostics.DebuggerDisplay("KindsAndIsDate: {ToString(),nq}")]
public readonly record struct KindsAndIsDate(PlotXAxisKind?[] Kinds, bool IsDate);
