// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>ControlChangesAreSavedAndCleanedUp</c> and the tests like it compare: saved, left, lines and settings.</summary>
/// <param name="Saved">The saved.</param>
/// <param name="Left">The left.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Settings">The settings.</param>
[System.Diagnostics.DebuggerDisplay("ControlChangesAreSavedAndCleanedUpObservation: {ToString(),nq}")]
internal readonly record struct ControlChangesAreSavedAndCleanedUpObservation(
    ControlChangesAreSavedAndCleanedUpObservationIsCrossHairVisibleAndIsVisible Saved,
    int Left,
    int Lines,
    int Settings);
