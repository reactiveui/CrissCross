// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>ControlChangesAreSavedAndCleanedUpObservation</c> and the tests like it compare: is cross hair visible and is visible.</summary>
/// <param name="IsCrossHairVisible">The is cross hair visible.</param>
/// <param name="IsVisible">The is visible.</param>
[System.Diagnostics.DebuggerDisplay("ControlChangesAreSavedAndCleanedUpObservationIsCrossHairVisibleAndIsVisible: {ToString(),nq}")]
internal readonly record struct ControlChangesAreSavedAndCleanedUpObservationIsCrossHairVisibleAndIsVisible(bool IsCrossHairVisible, bool IsVisible);
