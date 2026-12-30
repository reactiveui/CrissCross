// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>ModesTicksAndIsFixed</c> and the tests like it compare: is paused, is cross hair visible and show in legend.</summary>
/// <param name="IsPaused">The is paused.</param>
/// <param name="IsCrossHairVisible">The is cross hair visible.</param>
/// <param name="ShowInLegend">The show in legend.</param>
[System.Diagnostics.DebuggerDisplay("ModesTicksAndIsFixedIsPausedIsCrossHairVisibleAndShowInLegend: {ToString(),nq}")]
internal readonly record struct ModesTicksAndIsFixedIsPausedIsCrossHairVisibleAndShowInLegend(bool IsPaused, bool IsCrossHairVisible, bool ShowInLegend);
