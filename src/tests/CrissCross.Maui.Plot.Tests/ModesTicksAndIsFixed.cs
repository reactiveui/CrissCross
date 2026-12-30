// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>ChoicesAreUsed</c> and the tests like it compare: modes, ticks and is fixed.</summary>
/// <param name="Modes">The modes.</param>
/// <param name="Ticks">The ticks.</param>
/// <param name="IsFixed">The is fixed.</param>
[System.Diagnostics.DebuggerDisplay("ModesTicksAndIsFixed: {ToString(),nq}")]
internal readonly record struct ModesTicksAndIsFixed(
    ModesTicksAndIsFixedObservation Modes,
    ModesTicksAndIsFixedIsPausedIsCrossHairVisibleAndShowInLegend Ticks,
    bool IsFixed);
