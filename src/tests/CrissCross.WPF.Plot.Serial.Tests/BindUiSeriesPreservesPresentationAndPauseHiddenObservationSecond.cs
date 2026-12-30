// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>BindUiSeriesPreservesPresentationAndPause</c> and the tests like it compare: hidden, is visible, item name, is cross hair visible, width and top.
/// </summary>
/// <param name="Hidden">The hidden.</param>
/// <param name="IsVisible">The is visible.</param>
/// <param name="ItemName">The item name.</param>
/// <param name="IsCrossHairVisible">The is cross hair visible.</param>
/// <param name="Width">The width.</param>
/// <param name="Top">The top.</param>
[System.Diagnostics.DebuggerDisplay("BindUiSeriesPreservesPresentationAndPauseHiddenObservationSecond: {ToString(),nq}")]
internal readonly record struct BindUiSeriesPreservesPresentationAndPauseHiddenObservationSecond(
    bool Hidden,
    bool IsVisible,
    string? ItemName,
    bool IsCrossHairVisible,
    float Width,
    double Top);
