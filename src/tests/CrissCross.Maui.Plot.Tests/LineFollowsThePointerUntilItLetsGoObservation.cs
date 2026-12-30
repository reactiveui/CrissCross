// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>LineFollowsThePointerUntilItLetsGo</c> and the tests like it compare: dragged, left, label, is off during drag and is on after.</summary>
/// <param name="Dragged">The dragged.</param>
/// <param name="Left">The left.</param>
/// <param name="Label">The label.</param>
/// <param name="IsOffDuringDrag">The is off during drag.</param>
/// <param name="IsOnAfter">The is on after.</param>
[System.Diagnostics.DebuggerDisplay("LineFollowsThePointerUntilItLetsGoObservation: {ToString(),nq}")]
internal readonly record struct LineFollowsThePointerUntilItLetsGoObservation(double Dragged, double Left, string Label, bool IsOffDuringDrag, bool IsOnAfter);
