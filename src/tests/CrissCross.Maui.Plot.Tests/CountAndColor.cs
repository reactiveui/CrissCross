// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>CreateCursorValuesHandlesMissingPlotAndColor</c> and the tests like it compare: count and color.</summary>
/// <param name="Count">The count.</param>
/// <param name="Color">The color.</param>
[System.Diagnostics.DebuggerDisplay("CountAndColor: {ToString(),nq}")]
internal readonly record struct CountAndColor(int Count, CrissCross.Plot.Color Color);
