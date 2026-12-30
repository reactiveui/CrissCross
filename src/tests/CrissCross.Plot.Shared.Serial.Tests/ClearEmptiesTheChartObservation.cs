// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>ClearEmptiesTheChart</c> and the tests like it compare: is manual, count, lines, menu and labels.</summary>
/// <param name="IsManual">The is manual.</param>
/// <param name="Count">The count.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Menu">The menu.</param>
/// <param name="Labels">The labels.</param>
[System.Diagnostics.DebuggerDisplay("ClearEmptiesTheChartObservation: {ToString(),nq}")]
internal readonly record struct ClearEmptiesTheChartObservation(bool IsManual, int Count, int Lines, int Menu, int Labels);
