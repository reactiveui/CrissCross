// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>GesturesMoveZoomAndReset</c> and the tests like it compare: count, has moved, ratio and difference.</summary>
/// <param name="Count">The count.</param>
/// <param name="HasMoved">The has moved.</param>
/// <param name="Ratio">The ratio.</param>
/// <param name="Difference">The difference.</param>
[System.Diagnostics.DebuggerDisplay("GesturesMoveZoomAndResetObservation: {ToString(),nq}")]
internal readonly record struct GesturesMoveZoomAndResetObservation(int Count, bool HasMoved, double Ratio, double Difference);
