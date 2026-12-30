// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>NativePointerAddsMarkerAndDragsCrosshair</c> and the tests like it compare: marker count, tooltip and final x.</summary>
/// <param name="MarkerCount">The marker count.</param>
/// <param name="Tooltip">The tooltip.</param>
/// <param name="FinalX">The final x.</param>
[System.Diagnostics.DebuggerDisplay("MarkerCountTooltipAndFinalX: {ToString(),nq}")]
internal readonly record struct MarkerCountTooltipAndFinalX(int MarkerCount, string? Tooltip, double FinalX);
