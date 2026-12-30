// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>PointerMarksTheNearestPoint</c> and the tests like it compare: position, cross, text and empty.</summary>
/// <param name="Position">The position.</param>
/// <param name="Cross">The cross.</param>
/// <param name="Text">The text.</param>
/// <param name="Empty">The empty.</param>
[System.Diagnostics.DebuggerDisplay("PointerMarksTheNearestPointObservation: {ToString(),nq}")]
internal readonly record struct PointerMarksTheNearestPointObservation(Coordinates Position, Coordinates Cross, string Text, Coordinates Empty);
