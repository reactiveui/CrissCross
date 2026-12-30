// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>CrosshairLinesShowTheirCursorAndDrag</c> and the tests like it compare: empty, upright, level, untouched and dragged.</summary>
/// <param name="Empty">The empty.</param>
/// <param name="Upright">The upright.</param>
/// <param name="Level">The level.</param>
/// <param name="Untouched">The untouched.</param>
/// <param name="Dragged">The dragged.</param>
[System.Diagnostics.DebuggerDisplay("CrosshairLinesShowTheirCursorAndDragObservation: {ToString(),nq}")]
internal readonly record struct CrosshairLinesShowTheirCursorAndDragObservation(string? Empty, string? Upright, string? Level, XAndY Untouched, bool Dragged);
