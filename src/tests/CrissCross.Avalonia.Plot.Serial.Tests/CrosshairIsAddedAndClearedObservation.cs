// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>CrosshairIsAddedAndCleared</c> and the tests like it compare: first, second and count crosshairs result.</summary>
/// <param name="First">The first.</param>
/// <param name="Second">The second.</param>
/// <param name="CountCrosshairsResult">The count crosshairs result.</param>
[System.Diagnostics.DebuggerDisplay("CrosshairIsAddedAndClearedObservation: {ToString(),nq}")]
internal readonly record struct CrosshairIsAddedAndClearedObservation(int First, int Second, int CountCrosshairsResult);
