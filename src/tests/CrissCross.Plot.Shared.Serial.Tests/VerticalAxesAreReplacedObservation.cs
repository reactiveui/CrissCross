// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>VerticalAxesAreReplaced</c> and the tests like it compare: count, text, fore color, is shown and is old shown.</summary>
/// <param name="Count">The count.</param>
/// <param name="Text">The text.</param>
/// <param name="ForeColor">The fore color.</param>
/// <param name="IsShown">The is shown.</param>
/// <param name="IsOldShown">The is old shown.</param>
[System.Diagnostics.DebuggerDisplay("VerticalAxesAreReplacedObservation: {ToString(),nq}")]
internal readonly record struct VerticalAxesAreReplacedObservation(int Count, string Text, Color ForeColor, bool IsShown, bool IsOldShown);
