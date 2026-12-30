// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>DisposeTakesTheSeriesOutOfTheList</c> and the tests like it compare: drawn and left.</summary>
/// <param name="Drawn">The drawn.</param>
/// <param name="Left">The left.</param>
[System.Diagnostics.DebuggerDisplay("DisposeTakesTheSeriesOutOfTheListDrawnAndLeftSecond: {ToString(),nq}")]
internal readonly record struct DisposeTakesTheSeriesOutOfTheListDrawnAndLeftSecond(int Drawn, int Left);
