// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>ToolbarClickActionsUpdatesNativePlotState</c> and the tests like it compare: unlocked, pointer, count, cleared and background.</summary>
/// <param name="Unlocked">The unlocked.</param>
/// <param name="Pointer">The pointer.</param>
/// <param name="Count">The count.</param>
/// <param name="Cleared">The cleared.</param>
/// <param name="Background">The background.</param>
[System.Diagnostics.DebuggerDisplay("ToolbarClickActionsUpdatesNativePlotStateObservation: {ToString(),nq}")]
internal readonly record struct ToolbarClickActionsUpdatesNativePlotStateObservation(bool Unlocked, bool Pointer, int Count, int Cleared, string Background);
