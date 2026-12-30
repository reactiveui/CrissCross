// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>
/// What <c>ApplyCrosshairVisibilitySetsEverySeries</c> and the tests like it compare: first is cross hair visible and second is cross hair visible.
/// </summary>
/// <param name="FirstIsCrossHairVisible">The first is cross hair visible.</param>
/// <param name="SecondIsCrossHairVisible">The second is cross hair visible.</param>
[System.Diagnostics.DebuggerDisplay("ApplyCrosshairVisibilitySetsEverySeriesApplyCrosshairVisibilitySetsEverySeriesObservation: {ToString(),nq}")]
internal readonly record struct ApplyCrosshairVisibilitySetsEverySeriesApplyCrosshairVisibilitySetsEverySeriesObservation(
    ApplyCrosshairVisibilitySetsEverySeriesApplyCrosshairVisibilitySetsEverySeriesObservationObservation FirstIsCrossHairVisible,
    ApplyCrosshairVisibilitySetsEverySeriesApplyCrosshairVisibilitySetsEverySeriesObservationObservation SecondIsCrossHairVisible);
