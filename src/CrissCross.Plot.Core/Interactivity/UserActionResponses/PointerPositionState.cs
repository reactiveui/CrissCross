// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>Where the pointer was last seen.</summary>
/// <param name="Position">The place, or a place that is not a number when there is none.</param>
[System.Diagnostics.DebuggerDisplay("PointerPositionState: {Position}")]
public readonly record struct PointerPositionState(Pixel Position);
