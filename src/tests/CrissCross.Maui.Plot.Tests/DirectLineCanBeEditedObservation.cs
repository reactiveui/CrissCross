// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>DirectLineCanBeEdited</c> and the tests like it compare: look, ticks, is selected and panel name.</summary>
/// <param name="Look">The look.</param>
/// <param name="Ticks">The ticks.</param>
/// <param name="IsSelected">The is selected.</param>
/// <param name="PanelName">The panel name.</param>
[System.Diagnostics.DebuggerDisplay("DirectLineCanBeEditedObservation: {ToString(),nq}")]
internal readonly record struct DirectLineCanBeEditedObservation(
    DirectLineCanBeEditedObservationItemNameColorAndLineWidth Look,
    DirectLineCanBeEditedObservationIsCheckedIsPausedAndIsCrossHairVisible Ticks,
    bool IsSelected,
    string PanelName);
