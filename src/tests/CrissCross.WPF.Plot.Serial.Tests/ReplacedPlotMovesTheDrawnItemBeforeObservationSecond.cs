// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ReplacedPlotMovesTheDrawnItem</c> and the tests like it compare: before, left, empty and now.</summary>
/// <param name="Before">The before.</param>
/// <param name="Left">The left.</param>
/// <param name="Empty">The empty.</param>
/// <param name="Now">The now.</param>
[System.Diagnostics.DebuggerDisplay("ReplacedPlotMovesTheDrawnItemBeforeObservationSecond: {ToString(),nq}")]
internal readonly record struct ReplacedPlotMovesTheDrawnItemBeforeObservationSecond(int Before, int Left, int Empty, int Now);
