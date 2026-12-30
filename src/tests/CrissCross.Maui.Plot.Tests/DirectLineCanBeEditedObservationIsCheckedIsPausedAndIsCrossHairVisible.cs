// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>DirectLineCanBeEditedObservation</c> and the tests like it compare: is checked, is paused and is cross hair visible.</summary>
/// <param name="IsChecked">The is checked.</param>
/// <param name="IsPaused">The is paused.</param>
/// <param name="IsCrossHairVisible">The is cross hair visible.</param>
[System.Diagnostics.DebuggerDisplay("DirectLineCanBeEditedObservationIsCheckedIsPausedAndIsCrossHairVisible: {ToString(),nq}")]
internal readonly record struct DirectLineCanBeEditedObservationIsCheckedIsPausedAndIsCrossHairVisible(bool IsChecked, bool IsPaused, bool IsCrossHairVisible);
