// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>PointerMarksTheNearestPoint</c> and the tests like it compare: before, position, cross and text.</summary>
/// <param name="Before">The before.</param>
/// <param name="Position">The position.</param>
/// <param name="Cross">The cross.</param>
/// <param name="Text">The text.</param>
[System.Diagnostics.DebuggerDisplay("PointerMarksTheNearestPointBeforeObservation: {ToString(),nq}")]
internal readonly record struct PointerMarksTheNearestPointBeforeObservation(Coordinates Before, Coordinates Position, Coordinates Cross, string Text);
