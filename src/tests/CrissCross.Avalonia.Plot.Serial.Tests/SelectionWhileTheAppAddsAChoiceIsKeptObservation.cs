// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>SelectionWhileTheAppAddsAChoiceIsKept</c> and the tests like it compare: line color, shown, item count and count.</summary>
/// <param name="LineColor">The line color.</param>
/// <param name="Shown">The shown.</param>
/// <param name="ItemCount">The item count.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("SelectionWhileTheAppAddsAChoiceIsKeptObservation: {ToString(),nq}")]
internal readonly record struct SelectionWhileTheAppAddsAChoiceIsKeptObservation(string? LineColor, string? Shown, int ItemCount, int Count);
