// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>AssignLiveChartDataTakesOnlyTheRecordOfThePlotType</c> and the tests like it compare: ignored, drawn and count.</summary>
/// <param name="Ignored">The ignored.</param>
/// <param name="Drawn">The drawn.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("IgnoredDrawnAndCount: {ToString(),nq}")]
internal readonly record struct IgnoredDrawnAndCount(int Ignored, string Drawn, int Count);
