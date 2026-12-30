// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>SignalChangingToDatesKeepsOneLine</c> and the tests like it compare: count and horizontal range.</summary>
/// <param name="Count">The count.</param>
/// <param name="HorizontalRange">The horizontal range.</param>
[System.Diagnostics.DebuggerDisplay("CountAndHorizontalRange: {ToString(),nq}")]
internal readonly record struct CountAndHorizontalRange(int Count, CoordinateRange HorizontalRange);
